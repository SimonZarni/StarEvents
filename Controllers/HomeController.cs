using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // For SelectList
using Microsoft.EntityFrameworkCore; // For .Include() and .ToListAsync()
using StarEvents.Data; // Access to DbContext
using StarEvents.Models;
using StarEvents.ViewModels; // Access to our new ViewModel
using System.Diagnostics;

namespace StarEvents.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context; // Inject the database

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context; // Assign the injected context
        }

        // --- UPDATED INDEX METHOD ---
        // This will now accept search parameters
        public async Task<IActionResult> Index(int? categoryId, string searchString, string location)
        {
            // 1. Start with a base query for all upcoming events
            IQueryable<Event> eventsQuery = _context.Events
                .Include(e => e.Category) // Include category details
                .Include(e => e.Venue)    // Include venue details
                .Where(e => e.StartDateTime > DateTime.Now) // Only show future events
                .OrderBy(e => e.StartDateTime);

            // 2. Apply text search filter (Title or Description)
            if (!string.IsNullOrEmpty(searchString))
            {
                eventsQuery = eventsQuery.Where(e =>
                    e.Title.Contains(searchString) ||
                    e.Description.Contains(searchString));
            }

            // 3. Apply location filter (Venue Name or Address)
            if (!string.IsNullOrEmpty(location))
            {
                eventsQuery = eventsQuery.Where(e =>
                    e.Venue.Name.Contains(location) ||
                    e.Venue.Address.Contains(location));
            }

            // 4. Apply category filter
            if (categoryId.HasValue)
            {
                eventsQuery = eventsQuery.Where(e => e.CategoryId == categoryId.Value);
            }

            // 5. Create the View Model
            var viewModel = new EventSearchViewModel
            {
                // Execute the query and get the final list of events
                Events = await eventsQuery.ToListAsync(),

                // Get all categories to populate the search dropdown
                Categories = new SelectList(await _context.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", categoryId),

                // Pass the current search terms back to the view
                CategoryId = categoryId,
                SearchString = searchString,
                Location = location
            };

            return View(viewModel);
        }
        // --- END OF UPDATED INDEX METHOD ---

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .Include(e => e.Organizer)
                .Include(e => e.DiscountCodes) // --- ADD THIS LINE ---
                .FirstOrDefaultAsync(m => m.Id == id);

            if (@event == null)
            {
                return NotFound();
            }

            // Check if event is in the past
            ViewBag.IsPastEvent = @event.StartDateTime < DateTime.Now;

            // --- ADD THIS BLOCK ---
            // Find the first valid, active discount code for this event
            var activeDiscount = @event.DiscountCodes
                .FirstOrDefault(d => d.IsActive && d.ExpiryDate > DateTime.Now);

            ViewBag.ActiveDiscountCode = activeDiscount; // Pass the whole code object
                                                         // --- END OF ADDED BLOCK ---

            return View(@event);
        }
    }
}