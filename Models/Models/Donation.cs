using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversFoundation.Models.Models
{
    public class Donation
    {
        [Key]
        public int DonationID { get; set; }

        public string UserID { get; set; } // Change from int to string to match Identity

        public int ProjectID { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public DateTime DonationDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string PaymentMethod { get; set; } // Credit Card, PayPal, Bank Transfer

        // Navigation properties
        public virtual ApplicationUser User { get; set; }
        public virtual Project Project { get; set; }
    }
}
