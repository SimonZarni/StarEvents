using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace StarEvents.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int EventId { get; set; }
        // Navigation property
        public virtual Event Event { get; set; }

        [Required]
        public string CustomerId { get; set; }
        // Navigation property
        [ForeignKey("CustomerId")]
        public virtual ApplicationUser Customer { get; set; }

        public int NumberOfTickets { get; set; }

        public Guid? BookingToken { get; set; }


        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPrice { get; set; }

        public DateTime BookingDateTime { get; set; }

        public string PaymentStatus { get; set; } // e.g., "Pending", "Completed", "Failed"

        // --- ADD THESE PROPERTIES ---
        public decimal DiscountAmount { get; set; } = 0;

        // Foreign key for the discount code
        public int? DiscountCodeId { get; set; }
        public virtual DiscountCode DiscountCode { get; set; }
        // --- END OF ADDED PROPERTIES ---

        [Display(Name = "Points Earned")]
        public int PointsEarned { get; set; } = 0;

        [Display(Name = "Points Redeemed")]
        public int PointsRedeemed { get; set; } = 0;
        // --- END OF ADDED PROPERTIES ---

        // Navigation property: A booking has many tickets
        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}