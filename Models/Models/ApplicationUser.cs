using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversFoundation.Models.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        public string Role { get; set; } // Admin, Volunteer, Donor

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public string? PasswordHash { get; set; } // Match your VARBINARY column

        // Navigation properties from Part 1
        public virtual ICollection<Donation> Donations { get; set; }
        public virtual Volunteer VolunteerProfile { get; set; }


    }
}
