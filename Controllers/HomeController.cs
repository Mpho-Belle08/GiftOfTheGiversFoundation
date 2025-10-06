using GiftOfTheGiversFoundation.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // ADD THIS

namespace GiftOfTheGiversFoundation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Test database connection
                var canConnect = await _context.Database.CanConnectAsync();
                ViewBag.DatabaseStatus = canConnect ? "Connected" : "Failed";

                // Test if tables exist
                var usersCount = await _context.Users.CountAsync();
                ViewBag.UsersCount = usersCount;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.DatabaseStatus = $"Error: {ex.Message}";
                return View();
            }
        }
    }
}