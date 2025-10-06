using GiftOfTheGiversFoundation.Models.Models;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGiversFoundation.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // Your existing Part 1 tables
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<ProjectVolunteer> ProjectVolunteers { get; set; }

        // Part 2 tables
        public DbSet<DisasterIncident> DisasterIncidents { get; set; }
        public DbSet<ResourceDonation> ResourceDonations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Configure your existing Part 1 relationships
            builder.Entity<Donation>()
                .HasOne(d => d.User)
                .WithMany(u => u.Donations)
                .HasForeignKey(d => d.UserID);

            builder.Entity<DisasterIncident>()
                .HasOne(d => d.ReportedByUser)
                .WithMany()
                .HasForeignKey(d => d.ReportedByUserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ResourceDonation>()
                .HasOne(rd => rd.User)
                .WithMany()
                .HasForeignKey(rd => rd.UserID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<ResourceDonation>()
                .HasOne(rd => rd.DisasterIncident)
                .WithMany()
                .HasForeignKey(rd => rd.DisasterIncidentID)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<Volunteer>()
                .HasOne(v => v.User)
                .WithMany()
                .HasForeignKey(v => v.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProjectVolunteer>()
                .HasKey(pv => new { pv.ProjectID, pv.VolunteerID });

            builder.Entity<ProjectVolunteer>()
                .HasOne(pv => pv.Project)
                .WithMany(p => p.ProjectVolunteers)
                .HasForeignKey(pv => pv.ProjectID);

            builder.Entity<ProjectVolunteer>()
                .HasOne(pv => pv.Volunteer)
                .WithMany(v => v.ProjectVolunteers)
                .HasForeignKey(pv => pv.VolunteerID);
        }
    }
}
