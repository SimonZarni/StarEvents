using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StarEvents.Data;
using StarEvents.Models;

namespace StarEvents.Controllers
{
    public class VerifyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VerifyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Verify/Scan?token=...
        public async Task<IActionResult> Scan(Guid? token)
        {
            if (token == null)
            {
                return View("Error", "No token provided.");
            }

            // 1. Find the booking using the secure token
            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Customer) // Include customer to verify name
                .FirstOrDefaultAsync(b => b.BookingToken == token);

            // 2. Validation Logic
            if (booking == null)
            {
                ViewBag.Status = "INVALID";
                ViewBag.Message = "Ticket not found in system.";
                return View("Result");
            }

            // 3. Check Payment Status
            if (booking.PaymentStatus != "Completed")
            {
                ViewBag.Status = "Warning";
                ViewBag.Message = "Payment Pending. Do not admit.";
                return View("Result", booking);
            }

            // 4. Check Date (Optional: Only allow entry on the day of event)
            // For testing, we'll allow it anytime.

            ViewBag.Status = "VALID";
            ViewBag.Message = "Access Granted";

            return View("Result", booking);
        }
    }
}