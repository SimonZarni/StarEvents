using System.ComponentModel.DataAnnotations;

namespace StarEvents.Models
{
    public class Venue
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [StringLength(500)]
        public string Address { get; set; }

        public int Capacity { get; set; }

        // Navigation property: A venue can host many events
        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
    }
}