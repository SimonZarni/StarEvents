using StarEvents.Models;
using System.ComponentModel.DataAnnotations;

namespace StarEvents.ViewModels
{
    public class CreateBookingViewModel
    {
        // --- THIS IS THE FIX ---
        // Make the Event object nullable
        public Event? Event { get; set; }

        // The ID of the event
        public int EventId { get; set; }

        // The number of tickets the user wants to buy
        [Required]
        [Range(1, 10, ErrorMessage = "You can book between 1 and 10 tickets.")]
        [Display(Name = "Number of Tickets")]
        public int NumberOfTickets { get; set; }

        // --- ADD THIS PROPERTY ---
        [Display(Name = "Discount Code (Optional)")]
        public string? DiscountCode { get; set; }

        // --- ADD THESE PROPERTIES ---
        [Display(Name = "Redeem Points")]
        public int PointsToRedeem { get; set; } = 0; // The points user wants to spend

        // This is just for display
        public int CurrentUserPoints { get; set; } = 0;
        // --- END OF ADDED PROPERTIES ---
    }
}