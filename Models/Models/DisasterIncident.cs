using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversFoundation.Models.Models
{
    public class DisasterIncident
    {
        [Key]
        public int IncidentID { get; set; }

        [Required(ErrorMessage = "Title is required")]
        //[StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        //[StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Location is required")]
        //[StringLength(100, ErrorMessage = "Location cannot exceed 100 characters")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Incident date is required")]
        [DataType(DataType.Date)]
        public DateTime IncidentDate { get; set; }

        [Required(ErrorMessage = "Severity level is required")]
        public string Severity { get; set; } // Low, Medium, High, Critical

        public string Status { get; set; } = "Reported"; // Reported, Verified, In Progress, Resolved

        [Required]
        public int ReportedByUserID { get; set; }

        public DateTime ReportedDate { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual User ReportedByUser { get; set; }
    }
}