using System.ComponentModel.DataAnnotations;
namespace MessageFlow.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [RegularExpression(@"^[a-zA-ZçÇğĞıİöÖşŞüÜ\s]+$",
        ErrorMessage = "Ad soyad yalnızca harflerden oluşmalıdır.")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [RegularExpression(@"^0[0-9]{10}$",
        ErrorMessage = "Telefon numarası 11 haneli olmalıdır. Örnek: 05555555555")]
        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}