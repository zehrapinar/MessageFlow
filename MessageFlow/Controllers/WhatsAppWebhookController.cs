using MessageFlow.Data;
using MessageFlow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace MessageFlow.Controllers
{
    [Route("webhook/whatsapp")]
    public class WhatsAppWebhookController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<WhatsAppWebhookController> _logger;

        public WhatsAppWebhookController(
            ApplicationDbContext context,
            IConfiguration configuration,
            ILogger<WhatsAppWebhookController> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }


        [HttpGet]
        public IActionResult Verify(
            [FromQuery(Name = "hub.mode")] string mode,
            [FromQuery(Name = "hub.verify_token")] string verifyToken,
            [FromQuery(Name = "hub.challenge")] string challenge)
        {
            var configuredVerifyToken =
                _configuration["WhatsApp:VerifyToken"];

            if (mode == "subscribe" &&
                verifyToken == configuredVerifyToken)
            {
                return Content(
                    challenge,
                    "text/plain");
            }

            return Unauthorized();
        }


        [HttpPost]
        public async Task<IActionResult> Receive(
            [FromBody] JsonElement payload)
        {
            try
            {
                var entry =
                    payload.GetProperty("entry")[0];

                var changes =
                    entry.GetProperty("changes")[0];

                var value =
                    changes.GetProperty("value");


                if (!value.TryGetProperty(
                        "statuses",
                        out var statuses))
                {
                    return Ok();
                }


                foreach (var statusItem
                         in statuses.EnumerateArray())
                {
                    var externalMessageId =
                        statusItem
                            .GetProperty("id")
                            .GetString();

                    var status =
                        statusItem
                            .GetProperty("status")
                            .GetString();


                    if (string.IsNullOrWhiteSpace(
                            externalMessageId))
                    {
                        continue;
                    }


                    var message =
                        await _context.Messages
                            .FirstOrDefaultAsync(m =>
                                m.ExternalMessageId ==
                                externalMessageId);


                    if (message == null)
                    {
                        continue;
                    }


                    switch (status)
                    {
                        case "sent":

                            message.Status = MessageStatus.Sent;

                            _context.MessageLogs.Add(new MessageLog
                            {
                                MessageId = message.Id,
                                Status = MessageStatus.Sent,
                                Description = "Mesaj WhatsApp tarafından gönderildi olarak işaretlendi.",
                                CreatedAt = DateTime.Now
                            });

                            break;


                        case "delivered":

                            message.Status = MessageStatus.Delivered;

                            _context.MessageLogs.Add(new MessageLog
                            {
                                MessageId = message.Id,
                                Status = MessageStatus.Delivered,
                                Description = "Mesaj alıcının cihazına teslim edildi.",
                                CreatedAt = DateTime.Now
                            });

                            break;


                        case "read":

                            message.Status = MessageStatus.Read;

                            _context.MessageLogs.Add(new MessageLog
                            {
                                MessageId = message.Id,
                                Status = MessageStatus.Read,
                                Description = "Mesaj alıcı tarafından okundu.",
                                CreatedAt = DateTime.Now
                            });

                            break;


                        case "failed":

                            message.Status = MessageStatus.Failed;

                            _context.MessageLogs.Add(new MessageLog
                            {
                                MessageId = message.Id,
                                Status = MessageStatus.Failed,
                                Description = "WhatsApp webhook mesajın başarısız olduğunu bildirdi.",
                                CreatedAt = DateTime.Now
                            });

                            break;
                    }


                    message.UpdatedAt =
                        DateTime.Now;


                    await _context
                        .SaveChangesAsync();
                }


                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "WhatsApp webhook işlenirken hata oluştu.");

                return Ok();
            }
        }
    }
}