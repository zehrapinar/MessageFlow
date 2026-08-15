using System.Net.Mail;

namespace MessageFlow.Models
{
    public class Message
    {
        public int Id { get; set; }

        public int? ContactId { get; set; }
        public Contact? Contact { get; set; }

        public string RecipientPhone { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public DateTime? ScheduledAt { get; set; }
        public DateTime? SentAt { get; set; }

        public MessageStatus Status { get; set; }

        public int RetryCount { get; set; } = 0;

        public string? ExternalMessageId { get; set; }
        public string? ErrorMessage { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Attachment> Attachments { get; set; }
            = new List<Attachment>();

        public ICollection<MessageLog> MessageLogs { get; set; }
            = new List<MessageLog>();
    }
}