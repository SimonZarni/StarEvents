using StarEvents.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StarEvents.ViewModels
{
    public class EventDashboardViewModel
    {
        // Summary for the whole dashboard
        [Display(Name = "Total Revenue")]
        [DataType(DataType.Currency)]
        public decimal TotalRevenue { get; set; }

        [Display(Name = "Total Tickets Sold")]
        public int TotalTicketsSold { get; set; }

        [Display(Name = "Total Events")]
        public int TotalEvents { get; set; }

        // A list of stats for each event
        public List<EventSaleStats> EventStats { get; set; }

        public EventDashboardViewModel()
        {
            EventStats = new List<EventSaleStats>();
        }
    }

    // A helper class to hold stats for a single event
    public class EventSaleStats
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; }
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
        public int TicketsRemaining { get; set; }
    }
}