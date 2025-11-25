using System.ComponentModel.DataAnnotations;

namespace StarEvents.Models
{
    // This enum defines if the discount is a flat amount or a percentage
    public enum DiscountType
    {
        Percentage,
        FixedAmount
    }

    public class DiscountCode
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; } // e.g., "SUMMER20"

        [Required]
        public DiscountType Type { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Value { get; set; } // The 20 (for 20%) or 10 (for $10)

        [Required]
        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;

        public int? EventId { get; set; }
        public virtual Event? Event { get; set; }
        // Navigation property for tracking
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}