namespace GiftOfTheGiversFoundation.Models.Models
{
    public class ProjectVolunteer
    {
        public int ProjectID { get; set; }

        public int VolunteerID { get; set; }

        public DateTime AssignmentDate { get; set; }

        // Navigation properties
        public virtual Project Project { get; set; }
        public virtual Volunteer Volunteer { get; set; }
    }
}
