using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarEvents.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TicketPrice { get; set; }

        public int TicketsAvailable { get; set; }

        // Foreign Key for Category
        public int CategoryId { get; set; }
        // Navigation property
        public virtual Category Category { get; set; }

        // Foreign Key for Venue
        public int VenueId { get; set; }
        // Navigation property
        public virtual Venue Venue { get; set; }

        // Foreign Key for the Event Organizer (who is a user)
        public string OrganizerId { get; set; }
        // Navigation property
        [ForeignKey("OrganizerId")]
        public virtual ApplicationUser Organizer { get; set; }

        // Navigation property: An event has many bookings
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<DiscountCode> DiscountCodes { get; set; } = new List<DiscountCode>();
    }
}