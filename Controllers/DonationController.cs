using GiftOfTheGiversFoundation.Data;
using GiftOfTheGiversFoundation.Models.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGiversFoundation.Controllers
{
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Donation
        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var donations = _context.ResourceDonations
                .Include(d => d.User)
                .Include(d => d.DisasterIncident)
                .OrderByDescending(d => d.DonationDate)
                .ToList();

            return View(donations);
        }

        // GET: /Donation/Create
        public IActionResult Create()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            // Get active disasters for dropdown
            ViewBag.DisasterIncidents = _context.DisasterIncidents
                .Where(d => d.Status != "Resolved")
                .ToList();

            return View();
        }

        // POST: /Donation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ResourceDonation donation)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Get current user ID from session if available
                    var userId = HttpContext.Session.GetString("UserId");
                    if (!string.IsNullOrEmpty(userId))
                    {
                        donation.UserID = int.Parse(userId);
                    }

                    donation.DonationDate = DateTime.UtcNow;
                    donation.Status = "Pending";

                    _context.ResourceDonations.Add(donation);
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "Donation submitted successfully! Thank you for your generosity.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Error submitting donation: {ex.Message}";
                }
            }

            // Reload disasters for dropdown if validation fails
            ViewBag.DisasterIncidents = _context.DisasterIncidents
                .Where(d => d.Status != "Resolved")
                .ToList();

            return View(donation);
        }

        // GET: /Donation/Details/5
        public IActionResult Details(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            var donation = _context.ResourceDonations
                .Include(d => d.User)
                .Include(d => d.DisasterIncident)
                .FirstOrDefault(d => d.DonationID == id);

            if (donation == null)
            {
                return NotFound();
            }

            return View(donation);
        }

        // GET: /Donation/Edit/5 (Admin only)
        public IActionResult Edit(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            // Only admins can edit donations
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                TempData["ErrorMessage"] = "Only administrators can edit donations.";
                return RedirectToAction("Index");
            }

            var donation = _context.ResourceDonations.Find(id);
            if (donation == null)
            {
                return NotFound();
            }

            ViewBag.DisasterIncidents = _context.DisasterIncidents.ToList();
            return View(donation);
        }

        // POST: /Donation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ResourceDonation donation)
        {
            if (id != donation.DonationID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.ResourceDonations.Update(donation);
                    _context.SaveChanges();

                    TempData["SuccessMessage"] = "Donation updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DonationExists(donation.DonationID))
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

            ViewBag.DisasterIncidents = _context.DisasterIncidents.ToList();
            return View(donation);
        }

        // GET: /Donation/Delete/5 (Admin only)
        public IActionResult Delete(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return RedirectToAction("Login", "Account");
            }

            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                TempData["ErrorMessage"] = "Only administrators can delete donations.";
                return RedirectToAction("Index");
            }

            var donation = _context.ResourceDonations
                .Include(d => d.User)
                .Include(d => d.DisasterIncident)
                .FirstOrDefault(d => d.DonationID == id);

            if (donation == null)
            {
                return NotFound();
            }

            return View(donation);
        }

        // POST: /Donation/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var donation = _context.ResourceDonations.Find(id);
            if (donation != null)
            {
                _context.ResourceDonations.Remove(donation);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Donation deleted successfully!";
            }
            return RedirectToAction("Index");
        }

        // POST: /Donation/UpdateStatus/5 (Admin only)
        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var donation = _context.ResourceDonations.Find(id);
            if (donation != null)
            {
                donation.Status = status;
                _context.SaveChanges();
                return Json(new { success = true, message = "Status updated successfully!" });
            }

            return Json(new { success = false, message = "Donation not found" });
        }

        private bool DonationExists(int id)
        {
            return _context.ResourceDonations.Any(e => e.DonationID == id);
        }
    }
}
