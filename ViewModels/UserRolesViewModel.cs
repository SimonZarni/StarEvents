namespace StarEvents.ViewModels
{
    public class UserRolesViewModel
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // This will hold the roles, e.g., "Customer, Admin"
        public string Roles { get; set; }
    }
}