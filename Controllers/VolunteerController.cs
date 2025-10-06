using GiftOfTheGiversFoundation.Data;
using GiftOfTheGiversFoundation.Models.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversFoundation.Controllers
{
    public class VolunteerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VolunteerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Volunteer
        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var volunteers = _context.Volunteers
                .Include(v => v.User)
                .Include(v => v.ProjectVolunteers)
                    .ThenInclude(pv => pv.Project)
                .OrderBy(v => v.User.FullName)
                .ToList();

            return View(volunteers);
        }

        // GET: /Volunteer/Register
        public IActionResult Register()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            // Check if user already has a volunteer profile
            var userId = HttpContext.Session.GetString("UserId");
            var existingVolunteer = _context.Volunteers.FirstOrDefault(v => v.UserID == int.Parse(userId));

            if (existingVolunteer != null)
            {
                TempData["InfoMessage"] = "You already have a volunteer profile. You can update it below.";
                return RedirectToAction("Edit", new { id = existingVolunteer.VolunteerID });
            }

            return View();
        }

        // POST: /Volunteer/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Volunteer volunteer)
        {
            // Manually validate only the fields we need
            if (string.IsNullOrEmpty(volunteer.Skills))
            {
                ModelState.AddModelError("Skills", "Please select your skills");
            }

            if (string.IsNullOrEmpty(volunteer.Availability))
            {
                ModelState.AddModelError("Availability", "Please select your availability");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Get current user ID from session
                    var userId = HttpContext.Session.GetString("UserId");
                    if (string.IsNullOrEmpty(userId))
                    {
                        return RedirectToAction("Login", "Account");
                    }

                    // Create a new Volunteer object instead of using the bound model directly
                    var newVolunteer = new Volunteer
                    {
                        UserID = int.Parse(userId),
                        Skills = volunteer.Skills,
                        Availability = volunteer.Availability,
                        PhoneNumber = volunteer.PhoneNumber,
                        AdditionalNotes = volunteer.AdditionalNotes,
                        RegistrationDate = DateTime.UtcNow,
                        Status = "Active"
                        // Don't set navigation properties - they will be loaded when needed
                    };

                    _context.Volunteers.Add(newVolunteer);
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "Volunteer registration successful! Thank you for joining our team.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Error registering as volunteer: {ex.Message}";
                }
            }

            return View(volunteer);
        }
        // GET: /Volunteer/Details/5
        public IActionResult Details(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var volunteer = _context.Volunteers
                .Include(v => v.User)
                .Include(v => v.ProjectVolunteers)
                    .ThenInclude(pv => pv.Project)
                .FirstOrDefault(v => v.VolunteerID == id);

            if (volunteer == null)
            {
                return NotFound();
            }

            return View(volunteer);
        }

        // GET: /Volunteer/Edit/5
        public IActionResult Edit(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var volunteer = _context.Volunteers.Find(id);
            if (volunteer == null)
            {
                return NotFound();
            }

            // Check if user owns this volunteer profile or is admin
            var currentUserId = HttpContext.Session.GetString("UserId");
            var currentUserRole = HttpContext.Session.GetString("UserRole");

            if (volunteer.UserID != int.Parse(currentUserId) && currentUserRole != "Admin")
            {
                TempData["ErrorMessage"] = "You can only edit your own volunteer profile.";
                return RedirectToAction("Index");
            }

            return View(volunteer);
        }

        // POST: /Volunteer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Volunteer volunteer)
        {
            if (id != volunteer.VolunteerID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Volunteers.Update(volunteer);
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "Volunteer profile updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VolunteerExists(volunteer.VolunteerID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Index");
            }
            return View(volunteer);
        }

        // GET: /Volunteer/MyProfile
        public IActionResult MyProfile()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = HttpContext.Session.GetString("UserId");
            var volunteer = _context.Volunteers
                .Include(v => v.User)
                .Include(v => v.ProjectVolunteers)
                    .ThenInclude(pv => pv.Project)
                .FirstOrDefault(v => v.UserID == int.Parse(userId));

            if (volunteer == null)
            {
                TempData["InfoMessage"] = "You don't have a volunteer profile yet. Please register first.";
                return RedirectToAction("Register");
            }

            return View(volunteer);
        }

        // GET: /Volunteer/AvailableProjects
        public IActionResult AvailableProjects()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var availableProjects = _context.Projects
                .Where(p => p.Status == "Active")
                .OrderByDescending(p => p.StartDate)
                .ToList();

            return View(availableProjects);
        }

        // POST: /Volunteer/JoinProject/5
        [HttpPost]
        public IActionResult JoinProject(int projectId)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Please log in first." });
                }

                // Get volunteer ID for current user
                var volunteer = _context.Volunteers.FirstOrDefault(v => v.UserID == int.Parse(userId));
                if (volunteer == null)
                {
                    return Json(new { success = false, message = "Please register as a volunteer first." });
                }

                // Check if already assigned to this project
                var existingAssignment = _context.ProjectVolunteers
                    .FirstOrDefault(pv => pv.ProjectID == projectId && pv.VolunteerID == volunteer.VolunteerID);

                if (existingAssignment != null)
                {
                    return Json(new { success = false, message = "You are already assigned to this project." });
                }

                // Create new assignment
                var projectVolunteer = new ProjectVolunteer
                {
                    ProjectID = projectId,
                    VolunteerID = volunteer.VolunteerID,
                    AssignmentDate = DateTime.UtcNow
                };

                _context.ProjectVolunteers.Add(projectVolunteer);
                _context.SaveChanges();

                return Json(new { success = true, message = "Successfully joined the project!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error joining project: {ex.Message}" });
            }
        }

        // POST: /Volunteer/LeaveProject/5
        [HttpPost]
        public IActionResult LeaveProject(int projectId)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId");
                var volunteer = _context.Volunteers.FirstOrDefault(v => v.UserID == int.Parse(userId));

                if (volunteer != null)
                {
                    var assignment = _context.ProjectVolunteers
                        .FirstOrDefault(pv => pv.ProjectID == projectId && pv.VolunteerID == volunteer.VolunteerID);

                    if (assignment != null)
                    {
                        _context.ProjectVolunteers.Remove(assignment);
                        _context.SaveChanges();
                        return Json(new { success = true, message = "Successfully left the project." });
                    }
                }

                return Json(new { success = false, message = "Assignment not found." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error leaving project: {ex.Message}" });
            }
        }

        // POST: /Volunteer/UpdateStatus/5 (Admin only)
        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var volunteer = _context.Volunteers.Find(id);
            if (volunteer != null)
            {
                volunteer.Status = status;
                _context.SaveChanges();
                return Json(new { success = true, message = "Volunteer status updated successfully!" });
            }

            return Json(new { success = false, message = "Volunteer not found" });
        }

        private bool VolunteerExists(int id)
        {
            return _context.Volunteers.Any(e => e.VolunteerID == id);
        }
    }
}
