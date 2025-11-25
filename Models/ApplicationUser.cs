using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace StarEvents.Models
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        public string? ProfilePictureUrl { get; set; }

        // Navigation properties for relationships

        // A customer can have many bookings
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

        // An organizer can have many events
        public virtual ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();

        [Display(Name = "Loyalty Points")]
        public int LoyaltyPoints { get; set; } = 0;
    }
}