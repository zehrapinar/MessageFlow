namespace MessageFlow.Models
{
    public class MessageLog
    {
        public int Id { get; set; }

        public int MessageId { get; set; }
        public Message Message { get; set; } = null!;

        public MessageStatus Status { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}