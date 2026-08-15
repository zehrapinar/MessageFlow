using MessageFlow.Data;
using MessageFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MessageFlow.Services;

namespace MessageFlow.Controllers
{
    public class MessagesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly WhatsAppService _whatsAppService;

        public MessagesController(
            ApplicationDbContext context,
            WhatsAppService whatsAppService)
        {
            _context = context;
            _whatsAppService = whatsAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var contacts = await _context.Contacts
                .OrderBy(c => c.FullName)
                .ToListAsync();

            ViewBag.Contacts = contacts;

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
        int? ContactId,
        string? ManualPhone,
        string Content,
        string SendType,
        DateTime? ScheduledAt,
        IFormFile? Attachment)
        {
            Contact? contact = null;
            string? recipientPhone = null;


            // =========================
            // ALICI KONTROLÜ
            // =========================

            if (ContactId.HasValue)
            {
                contact = await _context.Contacts
                    .FindAsync(ContactId.Value);

                if (contact == null)
                {
                    ModelState.AddModelError(
                        "",
                        "Seçilen kişi bulunamadı.");
                }
                else
                {
                    recipientPhone = contact.PhoneNumber;
                }
            }
            else if (!string.IsNullOrWhiteSpace(ManualPhone))
            {
                ManualPhone = ManualPhone.Trim();

                if (!System.Text.RegularExpressions.Regex.IsMatch(
                        ManualPhone,
                        @"^0[0-9]{10}$"))
                {
                    ModelState.AddModelError(
                        "",
                        "Telefon numarası 0 ile başlayan 11 haneli bir numara olmalıdır.");
                }
                else
                {
                    recipientPhone = ManualPhone;
                }
            }
            else
            {
                ModelState.AddModelError(
                    "",
                    "Lütfen bir kişi seçin veya telefon numarası girin.");
            }


            // =========================
            // MESAJ KONTROLÜ
            // =========================

            if (string.IsNullOrWhiteSpace(Content))
            {
                ModelState.AddModelError(
                    "",
                    "Mesaj alanı boş bırakılamaz.");
            }
            else if (Content.Length > 1024)
            {
                ModelState.AddModelError(
                    "",
                    "Mesaj en fazla 1024 karakter olabilir.");
            }


            // =========================
            // TARİH KONTROLÜ
            // =========================

            if (SendType == "scheduled")
            {
                if (!ScheduledAt.HasValue)
                {
                    ModelState.AddModelError(
                        "",
                        "Lütfen gönderim tarihi ve saati seçin.");
                }
                else if (ScheduledAt.Value < DateTime.Now)
                {
                    ModelState.AddModelError(
                        "",
                        "Geçmiş bir tarih veya saat seçemezsiniz.");
                }
            }


            // =========================
            // DOSYA KONTROLÜ
            // =========================

            string? extension = null;

            if (Attachment != null &&
                Attachment.Length > 0)
            {
                extension = Path
                    .GetExtension(Attachment.FileName)
                    .ToLowerInvariant();

                string[] allowedExtensions =
                {
            ".jpg", ".jpeg", ".png",
            ".pdf", ".doc", ".docx",
            ".xls", ".xlsx",
            ".ppt", ".pptx",
            ".txt"
        };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "",
                        "Bu dosya türü desteklenmiyor.");
                }
                else
                {
                    long maxSize =
                        extension is ".jpg" or ".jpeg" or ".png"
                            ? 5 * 1024 * 1024
                            : 100 * 1024 * 1024;

                    if (Attachment.Length > maxSize)
                    {
                        ModelState.AddModelError(
                            "",
                            "Dosya izin verilen boyuttan büyük.");
                    }
                }
            }


            // =========================
            // VALIDATION
            // =========================

            if (!ModelState.IsValid)
            {
                ViewBag.Contacts = await _context.Contacts
                    .OrderBy(c => c.FullName)
                    .ToListAsync();

                return View();
            }


            // =========================
            // MESSAGE KAYDI
            // =========================

            var message = new Models.Message
            {
                ContactId = contact?.Id,

                RecipientPhone = recipientPhone!,

                Content = Content.Trim(),

                ScheduledAt =
                    SendType == "scheduled"
                        ? ScheduledAt
                        : null,

                Status =
                    SendType == "scheduled"
                        ? MessageStatus.Scheduled
                        : MessageStatus.Processing,

                RetryCount = 0,

                CreatedAt = DateTime.Now,

                UpdatedAt = DateTime.Now
            };

            _context.Messages.Add(message);

            await _context.SaveChangesAsync();


            Models.Attachment? savedAttachment = null;


            // =========================
            // DOSYA KAYDI
            // =========================

            if (Attachment != null &&
                Attachment.Length > 0 &&
                extension != null)
            {
                var uploadsFolder =
                    Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        "uploads");

                Directory.CreateDirectory(
                    uploadsFolder);

                var storedName =
                    Guid.NewGuid() + extension;

                var filePath =
                    Path.Combine(
                        uploadsFolder,
                        storedName);

                using (var stream =
                       new FileStream(
                           filePath,
                           FileMode.Create))
                {
                    await Attachment.CopyToAsync(
                        stream);
                }


                savedAttachment =
                    new Models.Attachment
                    {
                        MessageId = message.Id,

                        OriginalName =
                            Attachment.FileName,

                        StoredName =
                            storedName,

                        FilePath =
                            "/uploads/" + storedName,

                        ContentType =
                            Attachment.ContentType,

                        FileSize =
                            Attachment.Length,

                        CreatedAt =
                            DateTime.Now
                    };

                _context.Attachments.Add(
                    savedAttachment);

                await _context.SaveChangesAsync();
            }


            // =========================
            // PLANLANMIŞ MESAJ
            // =========================

            if (SendType == "scheduled")
            {
                TempData["SuccessMessage"] =
                    "Mesajınız başarıyla planlandı.";

                return RedirectToAction(
                    nameof(Create));
            }


            // =========================
            // ŞİMDİ GÖNDER
            // =========================

            _context.MessageLogs.Add(
                new MessageLog
                {
                    MessageId = message.Id,

                    Status =
                        MessageStatus.Processing,

                    Description =
                        "Mesaj hemen gönderilmek üzere işleme alındı.",

                    CreatedAt =
                        DateTime.Now
                });

            await _context.SaveChangesAsync();


            try
            {
                WhatsAppSendResult result;


                // DOSYA YOKSA
                if (savedAttachment == null)
                {
                    result =
                        await _whatsAppService
                            .SendTextMessageAsync(
                                message.RecipientPhone,
                                message.Content);
                }

                // DOSYA VARSA
                else
                {
                    var physicalPath =
                        Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            savedAttachment.FilePath
                                .TrimStart('/'));

                    var mediaId =
                        await _whatsAppService
                            .UploadMediaAsync(
                                physicalPath,
                                savedAttachment.ContentType);

                    var fileExtension =
                        Path.GetExtension(
                                savedAttachment.OriginalName)
                            .ToLowerInvariant();

                    bool isImage =
                        fileExtension == ".jpg" ||
                        fileExtension == ".jpeg" ||
                        fileExtension == ".png";


                    if (isImage)
                    {
                        result =
                            await _whatsAppService
                                .SendImageAsync(
                                    message.RecipientPhone,
                                    mediaId,
                                    message.Content);
                    }
                    else
                    {
                        result =
                            await _whatsAppService
                                .SendDocumentAsync(
                                    message.RecipientPhone,
                                    mediaId,
                                    savedAttachment.OriginalName,
                                    message.Content);
                    }
                }


                if (result.Success)
                {
                    message.Status =
                        MessageStatus.Sent;

                    message.SentAt =
                        DateTime.Now;

                    message.ExternalMessageId =
                        result.MessageId;

                    message.ErrorMessage =
                        null;


                    _context.MessageLogs.Add(
                        new MessageLog
                        {
                            MessageId = message.Id,

                            Status =
                                MessageStatus.Sent,

                            Description =
                                "Mesaj WhatsApp API tarafından kabul edildi.",

                            CreatedAt =
                                DateTime.Now
                        });


                    TempData["SuccessMessage"] =
                        "Mesaj WhatsApp üzerinden başarıyla gönderildi.";
                }
                else
                {
                    message.Status =
                        MessageStatus.Failed;

                    message.ErrorMessage =
                        "WhatsApp API mesajı kabul etmedi.";


                    _context.MessageLogs.Add(
                        new MessageLog
                        {
                            MessageId = message.Id,

                            Status =
                                MessageStatus.Failed,

                            Description =
                                message.ErrorMessage,

                            CreatedAt =
                                DateTime.Now
                        });


                    TempData["ErrorMessage"] =
                        "Mesaj gönderilemedi.";
                }
            }
            catch (Exception ex)
            {
                message.Status =
                    MessageStatus.Failed;

                message.ErrorMessage =
                    ex.Message;


                _context.MessageLogs.Add(
                    new MessageLog
                    {
                        MessageId = message.Id,

                        Status =
                            MessageStatus.Failed,

                        Description =
                            ex.Message,

                        CreatedAt =
                            DateTime.Now
                    });


                TempData["ErrorMessage"] =
                    "WhatsApp bağlantısında bir hata oluştu.";
            }


            message.UpdatedAt =
                DateTime.Now;

            await _context.SaveChangesAsync();


            return RedirectToAction(
                nameof(Create));
        }
        [HttpGet]
        public async Task<IActionResult> Scheduled()
        {
            var messages = await _context.Messages
                .Include(m => m.Contact)
                .Include(m => m.Attachments)
                .Where(m => m.Status == MessageStatus.Scheduled)
                .OrderBy(m => m.ScheduledAt)
                .ToListAsync();

            return View(messages);
        }
        [HttpGet]
        public async Task<IActionResult> EditScheduled(int id)
        {
            var message = await _context.Messages
                .Include(m => m.Contact)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (message == null)
            {
                return NotFound();
            }

            if (message.Status != MessageStatus.Scheduled)
            {
                return BadRequest();
            }

            ViewBag.Contacts = await _context.Contacts
                .OrderBy(c => c.FullName)
                .ToListAsync();

            return View(message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditScheduled(
     int id,
     int? ContactId,
     string Content,
     DateTime? ScheduledAt)
        {
            var message = await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == id);

            if (message == null)
            {
                return NotFound();
            }

            if (message.Status != MessageStatus.Scheduled)
            {
                return BadRequest();
            }

            var contact = ContactId.HasValue
                ? await _context.Contacts.FindAsync(ContactId.Value)
                : null;

            if (contact == null)
            {
                ModelState.AddModelError("", "Lütfen geçerli bir kişi seçin.");
            }

            if (string.IsNullOrWhiteSpace(Content))
            {
                ModelState.AddModelError("", "Mesaj boş bırakılamaz.");
            }
            else if (Content.Length > 1024)
            {
                ModelState.AddModelError("", "Mesaj en fazla 1024 karakter olabilir.");
            }

            if (ScheduledAt == null)
            {
                ModelState.AddModelError(
                    "",
                    "Gönderim tarihi ve saati zorunludur."
                );
            }
            else if (ScheduledAt.Value < DateTime.Now)
            {
                ModelState.AddModelError(
                    "",
                    "Geçmiş bir tarih veya saat seçemezsiniz."
                );
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Contacts = await _context.Contacts
                    .OrderBy(c => c.FullName)
                    .ToListAsync();

                message.ContactId = ContactId;
                message.Content = Content;
                message.ScheduledAt = ScheduledAt;

                return View(message);
            }

            message.ContactId = contact!.Id;
            message.RecipientPhone = contact.PhoneNumber;
            message.Content = Content.Trim();
            message.ScheduledAt = ScheduledAt;
            message.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Planlanan mesaj başarıyla güncellendi.";

            return RedirectToAction(nameof(Scheduled));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelScheduled(int id)
        {
            var message = await _context.Messages.FindAsync(id);

            if (message == null)
            {
                return NotFound();
            }

            if (message.Status != MessageStatus.Scheduled)
            {
                return BadRequest();
            }

            message.Status = MessageStatus.Cancelled;
            message.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Planlanan mesaj başarıyla iptal edildi.";

            return RedirectToAction(nameof(Scheduled));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendNow(int id)
        {
            var message = await _context.Messages
                .Include(m => m.Attachments)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (message == null)
            {
                return NotFound();
            }

            if (message.Status != MessageStatus.Scheduled)
            {
                TempData["InfoMessage"] =
                    "Bu mesaj zaten gönderilmiş veya gönderim işlemine alınmış.";

                return RedirectToAction(nameof(Scheduled));
            }


            // MESAJ İŞLEME ALINDI
            message.Status = MessageStatus.Processing;
            message.UpdatedAt = DateTime.Now;

            _context.MessageLogs.Add(new MessageLog
            {
                MessageId = message.Id,
                Status = MessageStatus.Processing,
                Description = "Mesaj manuel olarak şimdi gönderilmek üzere işleme alındı.",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();


            try
            {
                WhatsAppSendResult result;

                var attachment =
                    message.Attachments.FirstOrDefault();


                // DOSYA YOKSA
                if (attachment == null)
                {
                    result =
                        await _whatsAppService.SendTextMessageAsync(
                            message.RecipientPhone,
                            message.Content);
                }

                // DOSYA VARSA
                else
                {
                    var physicalPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        attachment.FilePath.TrimStart('/'));

                    var mediaId =
                        await _whatsAppService.UploadMediaAsync(
                            physicalPath,
                            attachment.ContentType);

                    var extension =
                        Path.GetExtension(attachment.OriginalName)
                            .ToLowerInvariant();

                    bool isImage =
                        extension == ".jpg" ||
                        extension == ".jpeg" ||
                        extension == ".png";


                    if (isImage)
                    {
                        result =
                            await _whatsAppService.SendImageAsync(
                                message.RecipientPhone,
                                mediaId,
                                message.Content);
                    }
                    else
                    {
                        result =
                            await _whatsAppService.SendDocumentAsync(
                                message.RecipientPhone,
                                mediaId,
                                attachment.OriginalName,
                                message.Content);
                    }
                }


                if (result.Success)
                {
                    message.Status =
                        MessageStatus.Sent;

                    message.SentAt =
                        DateTime.Now;

                    message.ErrorMessage =
                        null;

                    message.ExternalMessageId =
                        result.MessageId;


                    _context.MessageLogs.Add(new MessageLog
                    {
                        MessageId = message.Id,
                        Status = MessageStatus.Sent,
                        Description =
                            "Mesaj WhatsApp API tarafından kabul edildi.",
                        CreatedAt = DateTime.Now
                    });


                    TempData["SuccessMessage"] =
                        "Mesaj WhatsApp üzerinden başarıyla gönderildi.";
                }
                else
                {
                    message.Status =
                        MessageStatus.Failed;

                    message.ErrorMessage =
                        "WhatsApp API mesajı kabul etmedi.";


                    _context.MessageLogs.Add(new MessageLog
                    {
                        MessageId = message.Id,
                        Status = MessageStatus.Failed,
                        Description = message.ErrorMessage,
                        CreatedAt = DateTime.Now
                    });


                    TempData["ErrorMessage"] =
                        "Mesaj gönderilemedi.";
                }
            }
            catch (Exception ex)
            {
                message.Status =
                    MessageStatus.Failed;

                message.ErrorMessage =
                    ex.Message;


                _context.MessageLogs.Add(new MessageLog
                {
                    MessageId = message.Id,
                    Status = MessageStatus.Failed,
                    Description = ex.Message,
                    CreatedAt = DateTime.Now
                });


                TempData["ErrorMessage"] =
                    "WhatsApp bağlantısında bir hata oluştu.";
            }


            message.UpdatedAt =
                DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Scheduled));
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            var messages = await _context.Messages
                .Include(m => m.Contact)
                .Include(m => m.Attachments)
                .Where(m =>
    m.Status == MessageStatus.Sent ||
    m.Status == MessageStatus.Delivered ||
    m.Status == MessageStatus.Read ||
    m.Status == MessageStatus.Failed ||
    m.Status == MessageStatus.Cancelled)
                .OrderByDescending(m => m.UpdatedAt ?? m.CreatedAt)
                .ToListAsync();

            return View(messages);
        }
    }
}