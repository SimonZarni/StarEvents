using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StarEvents.Data;
using StarEvents.Models;
using StarEvents.ViewModels;
using System.Threading.Tasks;
using QRCoder; // For the QR code generator
using System.IO; // For MemoryStream
using System.Drawing; // For Bitmap
using System.Collections.Generic; // For List

namespace StarEvents.Controllers
{
    // --- IMPORTANT: The entire controller requires a user to be logged in ---
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> MyBookings()
        {
            // 1. Get the current user's ID
            var currentUserId = _userManager.GetUserId(User);

            // 2. Find all bookings for this user
            var bookings = await _context.Bookings
                .Where(b => b.CustomerId == currentUserId)
                .Include(b => b.Event) // Include the event details
                .Include(b => b.Event.Venue) // Include the venue details
                .OrderByDescending(b => b.BookingDateTime) // Show newest bookings first
                .ToListAsync();

            // 3. Pass the list of bookings to the view
            return View(bookings);
        }

        // GET: Bookings/Create?eventId=5
        // This is the page where the user chooses the number of tickets
        public async Task<IActionResult> Create(int eventId)
        {
            // Find the event they want to book
            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null)
            {
                return NotFound();
            }

            // Check if it's sold out or in the past
            if (@event.TicketsAvailable == 0 || @event.StartDateTime < DateTime.Now)
            {
                // If so, redirect back to the details page with an error
                TempData["ErrorMessage"] = "Sorry, this event is no longer available for booking.";
                return RedirectToAction("Details", "Home", new { id = eventId });
            }

            // --- ADD THIS LINE ---
            var customer = await _userManager.GetUserAsync(User);

            // Create the view model and pass the event details to it
            var viewModel = new CreateBookingViewModel
            {
                EventId = @event.Id,
                Event = @event,
                CurrentUserPoints = customer.LoyaltyPoints // <-- Pass the user's points
            };

            return View(viewModel);
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookingViewModel viewModel)
        {
            var @event = await _context.Events.FindAsync(viewModel.EventId);
            var customer = await _userManager.GetUserAsync(User);

            if (@event == null) return NotFound();

            // Pass user's points back to view in case of error
            viewModel.Event = @event;
            viewModel.CurrentUserPoints = customer.LoyaltyPoints;

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            if (@event.TicketsAvailable < viewModel.NumberOfTickets)
            {
                ModelState.AddModelError("", "Not enough tickets available.");
                return View(viewModel);
            }

            decimal originalTotalPrice = @event.TicketPrice * viewModel.NumberOfTickets;
            decimal priceAfterDiscounts = originalTotalPrice;

            // --- 1. DISCOUNT CODE LOGIC ---
            decimal promoDiscountAmount = 0;
            int? discountCodeId = null;

            if (!string.IsNullOrEmpty(viewModel.DiscountCode))
            {
                // (All your existing discount code validation logic...)
                var code = await _context.DiscountCodes
                    .FirstOrDefaultAsync(d => d.Code.ToUpper() == viewModel.DiscountCode.ToUpper());

                if (code == null) { ModelState.AddModelError("DiscountCode", "The discount code is not valid."); }
                else if (!code.IsActive) { ModelState.AddModelError("DiscountCode", "This code is no longer active."); }
                else if (code.ExpiryDate < DateTime.Now) { ModelState.AddModelError("DiscountCode", "This code has expired."); }
                else if (code.EventId.HasValue && code.EventId != @event.Id) { ModelState.AddModelError("DiscountCode", "This code is not valid for this event."); }
                else
                {
                    if (code.Type == DiscountType.Percentage) { promoDiscountAmount = originalTotalPrice * (code.Value / 100); }
                    else { promoDiscountAmount = code.Value; }

                    if (promoDiscountAmount > priceAfterDiscounts) { promoDiscountAmount = priceAfterDiscounts; }

                    discountCodeId = code.Id;
                    priceAfterDiscounts -= promoDiscountAmount; // Apply promo discount first
                }
            }

            // --- 2. LOYALTY POINTS LOGIC ---
            int pointsRedeemed = 0;
            decimal pointsDiscountAmount = 0;
            const decimal pointsToDollarRate = 100m; // 100 points = $1

            if (viewModel.PointsToRedeem > 0)
            {
                if (viewModel.PointsToRedeem > customer.LoyaltyPoints)
                {
                    ModelState.AddModelError("PointsToRedeem", "You do not have enough points.");
                }
                else if (viewModel.PointsToRedeem % pointsToDollarRate != 0)
                {
                    ModelState.AddModelError("PointsToRedeem", $"Points must be in multiples of {pointsToDollarRate}.");
                }
                else
                {
                    // Calculate $ value of points
                    pointsDiscountAmount = viewModel.PointsToRedeem / pointsToDollarRate;

                    // Check if points discount is more than the remaining price
                    if (pointsDiscountAmount > priceAfterDiscounts)
                    {
                        // Can't redeem more than the total
                        pointsDiscountAmount = priceAfterDiscounts;
                        // Recalculate points used based on the capped dollar amount
                        pointsRedeemed = (int)(pointsDiscountAmount * pointsToDollarRate);
                    }
                    else
                    {
                        pointsRedeemed = viewModel.PointsToRedeem;
                    }

                    priceAfterDiscounts -= pointsDiscountAmount; // Apply points discount
                }
            }

            // --- 3. FINAL VALIDATION ---
            if (!ModelState.IsValid)
            {
                return View(viewModel); // Return if any discount/points errors
            }

            // --- 4. CALCULATE POINTS EARNED ---
            // Rule: 10 points for every $1 spent on the *final* price
            int pointsEarned = (int)(priceAfterDiscounts * 10);

            // --- 5. CREATE BOOKING ---
            var booking = new Booking
            {
                EventId = @event.Id,
                CustomerId = customer.Id,
                NumberOfTickets = viewModel.NumberOfTickets,
                TotalPrice = priceAfterDiscounts, // The final price
                DiscountAmount = promoDiscountAmount,
                DiscountCodeId = discountCodeId,
                PointsRedeemed = pointsRedeemed,
                PointsEarned = pointsEarned,
                BookingDateTime = DateTime.Now,
                PaymentStatus = "Pending",
                BookingToken = Guid.NewGuid()
            };

            // 6. UPDATE EVENT & CUSTOMER
            @event.TicketsAvailable -= viewModel.NumberOfTickets;
            customer.LoyaltyPoints -= pointsRedeemed; // Subtract points spent
            customer.LoyaltyPoints += pointsEarned;   // Add points earned

            // --- 7. PAYMENT & SAVE ---
            bool paymentSuccessful = SimulatePayment(booking.TotalPrice);

            if (paymentSuccessful)
            {
                booking.PaymentStatus = "Completed";

                _context.Add(booking);
                _context.Update(@event);
                _context.Update(customer); // Save all user & booking changes

                await _context.SaveChangesAsync();

                // Create tickets
                for (int i = 0; i < booking.NumberOfTickets; i++)
                {
                    var ticket = new Ticket
                    {
                        BookingId = booking.Id,
                        TicketCode = $"B{booking.Id}-E{booking.EventId}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
                        IsValidated = false
                    };
                    _context.Tickets.Add(ticket);
                }

                await _context.SaveChangesAsync(); // Save the new tickets

                TempData["SuccessMessage"] = $"Booking complete! You earned {pointsEarned} points.";
                return RedirectToAction("Success", new { id = booking.Id });
            }
            else
            {
                // Don't charge points if payment fails
                ModelState.AddModelError("", "Payment failed. Please try again.");
                return View(viewModel);
            }
        }

        // A simple method to simulate a payment gateway
        private bool SimulatePayment(decimal amount)
        {
            // In a real app, this would call an external API
            // For this project, it will always succeed.
            return true;
        }

        // GET: Bookings/Success/5
        // This is the "Thank You" page
        public async Task<IActionResult> Success(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Event)
                .ThenInclude(e => e.Venue)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            // Security check: Make sure the logged-in user owns this booking
            if (booking.CustomerId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            return View(booking);
        }

        // GET: Bookings/Ticket/5
        [Authorize]
        public async Task<IActionResult> Ticket(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Event.Venue)
                 .Include(b => b.Customer)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null || booking.CustomerId != _userManager.GetUserId(User))
            {
                return NotFound();
            }

            // --- 1. ENSURE TOKEN EXISTS ---
            // If BookingToken is null (old booking or error), generate it now.
            if (booking.BookingToken == null)
            {
                booking.BookingToken = Guid.NewGuid();
                _context.Update(booking);
                await _context.SaveChangesAsync();
            }

            // --- 2. GENERATE URL ---
            // This constructs the link: https://localhost:7058/Verify/Scan?token=GUID
            //string baseUrl = $"{Request.Scheme}://{Request.Host}";
            string baseUrl = "https://aurelio-contaminable-headstrongly.ngrok-free.dev";
            string verifyUrl = $"{baseUrl}/Verify/Scan?token={booking.BookingToken}";

            // --- 3. GENERATE QR CODE IMAGE ---
            using (var qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(verifyUrl, QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new PngByteQRCode(qrCodeData))
                {
                    byte[] qrCodeImage = qrCode.GetGraphic(20);
                    // IMPORTANT: We store this in "ViewBag.QrCodeImage" (Singular)
                    ViewBag.QrCodeImage = Convert.ToBase64String(qrCodeImage);
                }
            }

            return View(booking);
        }
    }
}