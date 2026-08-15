using MessageFlow.Data;
using MessageFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace MessageFlow.Services
{
    public class ScheduledMessageWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ScheduledMessageWorker(
            IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                var whatsAppService = scope.ServiceProvider
                    .GetRequiredService<WhatsAppService>();

                var now = DateTime.Now;

                var messageIds = await context.Messages
                    .Where(m =>
                        m.Status == MessageStatus.Scheduled &&
                        m.ScheduledAt != null &&
                        m.ScheduledAt <= now)
                    .Select(m => m.Id)
                    .ToListAsync(stoppingToken);

                foreach (var messageId in messageIds)
                {
                    var claimed = await context.Messages
                        .Where(m =>
                            m.Id == messageId &&
                            m.Status == MessageStatus.Scheduled)
                        .ExecuteUpdateAsync(
                            setters => setters
                                .SetProperty(
                                    m => m.Status,
                                    MessageStatus.Processing),
                            stoppingToken);

                    if (claimed == 0)
                    {
                        continue;
                    }

                    var message = await context.Messages
                        .Include(m => m.Attachments)
                        .FirstAsync(
                            m => m.Id == messageId,
                            stoppingToken);


                    // Mesaj işleme alındı logu
                    context.MessageLogs.Add(new MessageLog
                    {
                        MessageId = message.Id,
                        Status = MessageStatus.Processing,
                        Description = "Planlanan mesaj gönderim için işleme alındı.",
                        CreatedAt = DateTime.Now
                    });


                    try
                    {
                        WhatsAppSendResult result;

                        var attachment =
                            message.Attachments.FirstOrDefault();


                        // DOSYA YOKSA
                        if (attachment == null)
                        {
                            result =
                                await whatsAppService
                                    .SendTextMessageAsync(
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
                                await whatsAppService.UploadMediaAsync(
                                    physicalPath,
                                    attachment.ContentType);

                            var extension =
                                Path.GetExtension(
                                        attachment.OriginalName)
                                    .ToLowerInvariant();

                            bool isImage =
                                extension == ".jpg" ||
                                extension == ".jpeg" ||
                                extension == ".png";

                            if (isImage)
                            {
                                result =
                                    await whatsAppService.SendImageAsync(
                                        message.RecipientPhone,
                                        mediaId,
                                        message.Content);
                            }
                            else
                            {
                                result =
                                    await whatsAppService.SendDocumentAsync(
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


                            // Başarılı gönderim logu
                            context.MessageLogs.Add(new MessageLog
                            {
                                MessageId = message.Id,
                                Status = MessageStatus.Sent,
                                Description =
                                    "Mesaj WhatsApp API tarafından kabul edildi.",
                                CreatedAt = DateTime.Now
                            });
                        }
                        else
                        {
                            message.Status =
                                MessageStatus.Failed;

                            message.ErrorMessage =
                                "WhatsApp API mesajı kabul etmedi.";


                            // Başarısız gönderim logu
                            context.MessageLogs.Add(new MessageLog
                            {
                                MessageId = message.Id,
                                Status = MessageStatus.Failed,
                                Description =
                                    message.ErrorMessage,
                                CreatedAt = DateTime.Now
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        message.Status =
                            MessageStatus.Failed;

                        message.ErrorMessage =
                            ex.Message;


                        // Exception logu
                        context.MessageLogs.Add(new MessageLog
                        {
                            MessageId = message.Id,
                            Status = MessageStatus.Failed,
                            Description = ex.Message,
                            CreatedAt = DateTime.Now
                        });
                    }


                    message.UpdatedAt =
                        DateTime.Now;

                    await context.SaveChangesAsync(
                        stoppingToken);
                }


                await Task.Delay(
                    TimeSpan.FromSeconds(30),
                    stoppingToken);
            }
        }
    }
}