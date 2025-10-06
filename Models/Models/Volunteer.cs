using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversFoundation.Models.Models
{
    public class Volunteer
    {
        [Key]
        public int VolunteerID { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Please select your skills")]
        public string Skills { get; set; }

        [Required(ErrorMessage = "Please select your availability")]
        public string Availability { get; set; } // Full-time, Part-time, Weekends, Emergency

        [Phone(ErrorMessage = "Please enter a valid phone number")]
        public string PhoneNumber { get; set; }

        [StringLength(500, ErrorMessage = "Additional notes cannot exceed 500 characters")]
        public string AdditionalNotes { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Active"; // Active, Inactive, Suspended

        // Navigation properties - REMOVE Required attribute
        public virtual User User { get; set; }
        public virtual ICollection<ProjectVolunteer> ProjectVolunteers { get; set; }
    }
}
