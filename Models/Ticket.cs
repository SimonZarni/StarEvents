using System.ComponentModel.DataAnnotations;

namespace StarEvents.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        public int BookingId { get; set; }
        // Navigation property
        public virtual Booking Booking { get; set; }

        [Required]
        public string TicketCode { get; set; } // This will be our unique QR code data

        public bool IsValidated { get; set; } = false;
    }
}