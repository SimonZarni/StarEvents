using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StarEvents.Data;
using StarEvents.Models;
using StarEvents.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace StarEvents.Controllers
{
    [Authorize(Roles = "Admin,EventOrganizer")]
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        // Inject UserManager
        public EventsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Events
        // Modified to include related Category, Venue, and Organizer names
        public async Task<IActionResult> Index()
        {
            // Only show events created by the current user if they are an EventOrganizer
            // Admins get to see all events
            IQueryable<Event> events = _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .Include(e => e.Organizer);

            if (User.IsInRole("EventOrganizer") && !User.IsInRole("Admin"))
            {
                var currentUserId = _userManager.GetUserId(User);
                events = events.Where(e => e.OrganizerId == currentUserId);
            }

            return View(await events.ToListAsync());
        }

        // GET: Events/Details/5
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
                .FirstOrDefaultAsync(m => m.Id == id);

            if (@event == null)
            {
                return NotFound();
            }

            // Security check: Organizer can only see their own event details
            if (User.IsInRole("EventOrganizer") && !User.IsInRole("Admin") && @event.OrganizerId != _userManager.GetUserId(User))
            {
                return Forbid(); // Access Denied
            }

            return View(@event);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            // Call our new method to load dropdowns
            LoadDropdowns();
            return View();
        }

        // POST: Events/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,StartDateTime,EndDateTime,TicketPrice,TicketsAvailable,CategoryId,VenueId")] Event @event)
        {
            // 1. Set the OrganizerId
            var currentUserId = _userManager.GetUserId(User);
            @event.OrganizerId = currentUserId;

            // 2. Clear out ALL potential validation errors for fields
            //    we set manually or that are navigation properties.
            ModelState.Remove("Organizer");
            ModelState.Remove("Category");
            ModelState.Remove("Venue");
            ModelState.Remove("OrganizerId"); // <-- The key fix

            // 3. Now, check if the *rest* of the model is valid
            if (ModelState.IsValid)
            {
                _context.Add(@event);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // 4. If we are here, something *else* is wrong.
            // (e.g., Title is missing, or Date is invalid)
            LoadDropdowns(@event.CategoryId, @event.VenueId);
            return View(@event);
        }
        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Events.FindAsync(id);
            if (@event == null)
            {
                return NotFound();
            }

            // Security check: Organizer can only edit their own events
            if (User.IsInRole("EventOrganizer") && !User.IsInRole("Admin") && @event.OrganizerId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            LoadDropdowns(@event.CategoryId, @event.VenueId);
            return View(@event);
        }

        // POST: Events/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,StartDateTime,EndDateTime,TicketPrice,TicketsAvailable,CategoryId,VenueId")] Event @event)
        {
            if (id != @event.Id)
            {
                return NotFound();
            }

            // Fetch original event to preserve OrganizerId
            var originalEvent = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (originalEvent == null)
            {
                return NotFound();
            }

            // Security check
            if (User.IsInRole("EventOrganizer") && !User.IsInRole("Admin") && originalEvent.OrganizerId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            // 1. Set the OrganizerId
            @event.OrganizerId = originalEvent.OrganizerId;

            // 2. Clear out ALL potential validation errors
            ModelState.Remove("Organizer");
            ModelState.Remove("Category");
            ModelState.Remove("Venue");
            ModelState.Remove("OrganizerId"); // <-- The key fix

            // 3. Now, check if the *rest* of the model is valid
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Events.Any(e => e.Id == @event.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            // 4. If we are here, something *else* is wrong.
            LoadDropdowns(@event.CategoryId, @event.VenueId);
            return View(@event);
        }
        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var @event = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .Include(e => e.Organizer)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (@event == null)
            {
                return NotFound();
            }

            // Security check
            if (User.IsInRole("EventOrganizer") && !User.IsInRole("Admin") && @event.OrganizerId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            return View(@event);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var @event = await _context.Events.FindAsync(id);
            if (@event == null)
            {
                return NotFound();
            }

            // Security check
            if (User.IsInRole("EventOrganizer") && !User.IsInRole("Admin") && @event.OrganizerId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            _context.Events.Remove(@event);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // This is a helper method to load Venues and Categories into the ViewBag
        private void LoadDropdowns(object selectedCategory = null, object selectedVenue = null)
        {
            ViewBag.CategoryId = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name", selectedCategory);
            ViewBag.VenueId = new SelectList(_context.Venues.OrderBy(v => v.Name), "Id", "Name", selectedVenue);
        }

        // GET: Events/Dashboard
        [Authorize(Roles = "Admin,EventOrganizer")]
        public async Task<IActionResult> Dashboard()
        {
            var viewModel = new EventDashboardViewModel();

            // 1. Get the events for the current user
            IQueryable<Event> eventsQuery = _context.Events
                .Include(e => e.Bookings); // We need bookings to calculate sales

            var currentUserId = _userManager.GetUserId(User);

            // Admins see all events, Organizers see only their own
            if (User.IsInRole("EventOrganizer") && !User.IsInRole("Admin"))
            {
                eventsQuery = eventsQuery.Where(e => e.OrganizerId == currentUserId);
            }

            var events = await eventsQuery.ToListAsync();

            // 2. Calculate stats for each event
            foreach (var e in events)
            {
                var stats = new EventSaleStats
                {
                    EventId = e.Id,
                    EventTitle = e.Title,
                    TicketsRemaining = e.TicketsAvailable,
                    // Calculate sales ONLY from "Completed" bookings
                    TicketsSold = e.Bookings.Where(b => b.PaymentStatus == "Completed").Sum(b => b.NumberOfTickets),
                    Revenue = e.Bookings.Where(b => b.PaymentStatus == "Completed").Sum(b => b.TotalPrice)
                };
                viewModel.EventStats.Add(stats);
            }

            // 3. Calculate total summary stats
            viewModel.TotalEvents = events.Count;
            viewModel.TotalTicketsSold = viewModel.EventStats.Sum(s => s.TicketsSold);
            viewModel.TotalRevenue = viewModel.EventStats.Sum(s => s.Revenue);

            return View(viewModel);
        }
    }
}
