using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversFoundation.Models.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; } 


        [Required]
        public string Role { get; set; } // Admin, Volunteer, Donor

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Donation> Donations { get; set; }
    }
}