using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversFoundation.Models.Models
{
    public class ResourceDonation
    {
        [Key]
        public int DonationID { get; set; }

        [Required(ErrorMessage = "Donor name is required")]
        [StringLength(100, ErrorMessage = "Donor name cannot exceed 100 characters")]
        public string DonorName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string DonorEmail { get; set; }

        [Required(ErrorMessage = "Item type is required")]
        public string ItemType { get; set; } // Food, Clothing, Medical, Other

        [Required(ErrorMessage = "Item description is required")]
        [StringLength(100, ErrorMessage = "Description cannot exceed 100 characters")]
        public string ItemDescription { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 10000, ErrorMessage = "Quantity must be between 1 and 10,000")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Donation type is required")]
        public string DonationType { get; set; } // Monetary, Goods, Services

        public DateTime DonationDate { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Pending"; // Pending, Received, Distributed

        // Optional: Link to logged-in user
        public int? UserID { get; set; }

        // Optional: Link to specific disaster
        public int? DisasterIncidentID { get; set; }

        // Navigation properties
        public virtual User User { get; set; }
        public virtual DisasterIncident DisasterIncident { get; set; }

    }
}
