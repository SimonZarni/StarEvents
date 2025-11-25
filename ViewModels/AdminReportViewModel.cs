using StarEvents.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StarEvents.ViewModels
{
    public class AdminReportViewModel
    {
        // Overall Sales Stats
        [Display(Name = "Total System Revenue")]
        [DataType(DataType.Currency)]
        public decimal TotalSystemRevenue { get; set; }

        [Display(Name = "Total Tickets Sold")]
        public int TotalTicketsSold { get; set; }

        [Display(Name = "Total Bookings")]
        public int TotalBookings { get; set; }

        // User Stats
        [Display(Name = "Total Users")]
        public int TotalUsers { get; set; }

        [Display(Name = "Total Customers")]
        public int TotalCustomers { get; set; }

        [Display(Name = "Total Organizers")]
        public int TotalOrganizers { get; set; }

        // Event Stats
        [Display(Name = "Total Events")]
        public int TotalEvents { get; set; }

        [Display(Name = "Upcoming Events")]
        public int UpcomingEvents { get; set; }

        // Lists for detailed tables
        public List<Event> AllEvents { get; set; }
        public List<ApplicationUser> RecentUsers { get; set; }
    }
}