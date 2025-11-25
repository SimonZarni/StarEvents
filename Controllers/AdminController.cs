using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StarEvents.Data;
using StarEvents.Models;
using StarEvents.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace StarEvents.Controllers
{
    // --- THIS ENTIRE CONTROLLER IS FOR ADMINS ONLY ---
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Admin/Index (This will be our main report page)
        public async Task<IActionResult> Index()
        {
            var viewModel = new AdminReportViewModel();

            // --- 1. Get Sales Stats ---
            var completedBookings = await _context.Bookings
                .Where(b => b.PaymentStatus == "Completed")
                .ToListAsync();

            viewModel.TotalSystemRevenue = completedBookings.Sum(b => b.TotalPrice);
            viewModel.TotalTicketsSold = completedBookings.Sum(b => b.NumberOfTickets);
            viewModel.TotalBookings = completedBookings.Count;

            // --- 2. Get User Stats ---
            var users = await _userManager.Users.ToListAsync();
            viewModel.TotalUsers = users.Count;

            // Get user roles
            var customerRoleId = _context.Roles.FirstOrDefault(r => r.Name == "Customer")?.Id;
            var organizerRoleId = _context.Roles.FirstOrDefault(r => r.Name == "EventOrganizer")?.Id;

            viewModel.TotalCustomers = await _context.UserRoles.CountAsync(ur => ur.RoleId == customerRoleId);
            viewModel.TotalOrganizers = await _context.UserRoles.CountAsync(ur => ur.RoleId == organizerRoleId);

            // --- 3. Get Event Stats ---
            viewModel.TotalEvents = await _context.Events.CountAsync();
            viewModel.UpcomingEvents = await _context.Events.CountAsync(e => e.StartDateTime > DateTime.Now);

            // --- 4. Get Detailed Lists ---
            viewModel.AllEvents = await _context.Events
                .Include(e => e.Organizer)
                .Include(e => e.Venue)
                .OrderByDescending(e => e.StartDateTime)
                .ToListAsync();

            viewModel.RecentUsers = users.OrderByDescending(u => u.Id).Take(10).ToList(); // Just an example, Identity doesn't have a CreatedDate by default

            return View(viewModel);
        }

        // GET: Admin/ManageUsers
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            var viewModel = new List<UserRolesViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                viewModel.Add(new UserRolesViewModel
                {
                    UserId = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Roles = string.Join(", ", roles) // Join all roles into a string
                });
            }

            return View(viewModel);
        }

        // POST: Admin/PromoteToOrganizer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PromoteToOrganizer(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Remove from Customer, Add to EventOrganizer
            await _userManager.RemoveFromRoleAsync(user, "Customer");
            await _userManager.AddToRoleAsync(user, "EventOrganizer");

            return RedirectToAction(nameof(ManageUsers));
        }

        // POST: Admin/DemoteToCustomer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DemoteToCustomer(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Remove from EventOrganizer, Add to Customer
            await _userManager.RemoveFromRoleAsync(user, "EventOrganizer");
            await _userManager.AddToRoleAsync(user, "Customer");

            return RedirectToAction(nameof(ManageUsers));
        }
    }
}