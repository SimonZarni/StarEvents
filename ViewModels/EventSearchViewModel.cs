using Microsoft.AspNetCore.Mvc.Rendering;
using StarEvents.Models;

namespace StarEvents.ViewModels
{
    public class EventSearchViewModel
    {
        // The list of events we found
        public List<Event> Events { get; set; }

        // The list of categories for the search dropdown
        public SelectList Categories { get; set; }

        // The selected category ID (if any)
        public int? CategoryId { get; set; }

        // The text a user is searching for (by title or description)
        public string SearchString { get; set; }

        // The text a user is searching for (by location/venue name)
        public string Location { get; set; }
    }
}