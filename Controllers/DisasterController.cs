using GiftOfTheGiversFoundation.Data;
using GiftOfTheGiversFoundation.Models.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGiversFoundation.Controllers
{
    public class DisasterController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DisasterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Disaster
        public IActionResult Index()
        {
            // Check if user is logged in
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var incidents = _context.DisasterIncidents
                .Include(d => d.ReportedByUser)
                .OrderByDescending(d => d.ReportedDate)
                .ToList();

            return View(incidents);
        }

        // GET: /Disaster/Create
        public IActionResult Create()
        {
            // Check if user is logged in
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // POST: /Disaster/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DisasterIncident incident)
        {
            Console.WriteLine("=== CREATE INCIDENT START ===");
            Console.WriteLine($"ModelState IsValid: {ModelState.IsValid}");

            if (ModelState.IsValid)
            {
                try
                {
                    // Get current user ID from session
                    var userId = HttpContext.Session.GetString("UserId");
                    Console.WriteLine($"UserID from session: {userId}");

                    if (string.IsNullOrEmpty(userId))
                    {
                        Console.WriteLine("No user session - redirecting to login");
                        return RedirectToAction("Login", "Account");
                    }

                    incident.ReportedByUserID = int.Parse(userId);
                    incident.ReportedDate = DateTime.UtcNow;
                    incident.Status = "Reported";

                    Console.WriteLine($"Incident details - Title: {incident.Title}, Location: {incident.Location}, UserID: {incident.ReportedByUserID}");

                    _context.DisasterIncidents.Add(incident);
                    var saveResult = _context.SaveChanges();

                    Console.WriteLine($"SaveChanges result: {saveResult} rows affected");
                    Console.WriteLine($"New Incident ID: {incident.IncidentID}");

                    TempData["SuccessMessage"] = "Incident reported successfully!";
                    Console.WriteLine("=== CREATE INCIDENT SUCCESS ===");
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"=== CREATE INCIDENT ERROR ===");
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                    TempData["ErrorMessage"] = $"Error reporting incident: {ex.Message}";
                }
            }
            else
            {
                Console.WriteLine("=== MODEL STATE ERRORS ===");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Error: {error.ErrorMessage}");
                }
                TempData["ErrorMessage"] = "Please fix the validation errors below.";
            }

            Console.WriteLine("=== CREATE INCIDENT FAILED ===");
            return View(incident);
        }

        // GET: /Disaster/Details/5
        public IActionResult Details(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var incident = _context.DisasterIncidents
                .Include(d => d.ReportedByUser)
                .FirstOrDefault(d => d.IncidentID == id);

            if (incident == null)
            {
                return NotFound();
            }

            return View(incident);
        }

        // GET: /Disaster/Edit/5
        public IActionResult Edit(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var incident = _context.DisasterIncidents.Find(id);
            if (incident == null)
            {
                return NotFound();
            }

            // Check if user owns this incident or is admin
            var currentUserId = HttpContext.Session.GetString("UserId");
            var currentUserRole = HttpContext.Session.GetString("UserRole");

            if (incident.ReportedByUserID != int.Parse(currentUserId) && currentUserRole != "Admin")
            {
                TempData["ErrorMessage"] = "You can only edit incidents you reported.";
                return RedirectToAction("Index");
            }

            return View(incident);
        }

        // POST: /Disaster/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DisasterIncident incident)
        {
            if (id != incident.IncidentID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.DisasterIncidents.Update(incident);
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "Incident updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DisasterIncidentExists(incident.IncidentID))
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
            return View(incident);
        }

        // GET: /Disaster/Delete/5
        public IActionResult Delete(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var incident = _context.DisasterIncidents
                .Include(d => d.ReportedByUser)
                .FirstOrDefault(d => d.IncidentID == id);

            if (incident == null)
            {
                return NotFound();
            }

            // Check if user owns this incident or is admin
            var currentUserId = HttpContext.Session.GetString("UserId");
            var currentUserRole = HttpContext.Session.GetString("UserRole");

            if (incident.ReportedByUserID != int.Parse(currentUserId) && currentUserRole != "Admin")
            {
                TempData["ErrorMessage"] = "You can only delete incidents you reported.";
                return RedirectToAction("Index");
            }

            return View(incident);
        }

        // POST: /Disaster/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var incident = _context.DisasterIncidents.Find(id);
            if (incident != null)
            {
                _context.DisasterIncidents.Remove(incident);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Incident deleted successfully!";
            }
            return RedirectToAction("Index");
        }

        private bool DisasterIncidentExists(int id)
        {
            return _context.DisasterIncidents.Any(e => e.IncidentID == id);
        }
    }
}