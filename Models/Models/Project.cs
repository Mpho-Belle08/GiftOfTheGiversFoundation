using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversFoundation.Models.Models
{
    public class Project
    {
        [Key]
        public int ProjectID { get; set; }

        [Required]
        [StringLength(100)]
        public string ProjectName { get; set; }

        public string Description { get; set; }

        [Required]
        [StringLength(100)]
        public string Location { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        public string Status { get; set; } // Active, Completed, Planned

        public decimal Budget { get; set; } = 0.00m;

        // Navigation properties
        public virtual ICollection<Donation> Donations { get; set; }
        public virtual ICollection<ProjectVolunteer> ProjectVolunteers { get; set; }
    }
}
