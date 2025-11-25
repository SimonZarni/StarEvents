using System.ComponentModel.DataAnnotations;

namespace StarEvents.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        // Navigation property: A category can have many events
        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
    }
}