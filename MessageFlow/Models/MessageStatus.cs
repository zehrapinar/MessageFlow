namespace MessageFlow.Models
{
    public enum MessageStatus : byte
    {
        Scheduled = 1,
        Processing = 2,
        Sent = 3,
        Failed = 4,
        Cancelled = 5,
        Delivered = 6,
        Read = 7
    }
}