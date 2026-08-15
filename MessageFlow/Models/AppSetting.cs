namespace MessageFlow.Models
{
    public class AppSetting
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "Zehra Pınar";

        public string PhoneNumber { get; set; } = "";

        public string TimeZone { get; set; } = "Europe/Istanbul";

        public bool WhatsAppConnected { get; set; } = true;

        public string? WhatsAppPhoneNumber { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}