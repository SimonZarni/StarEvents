using Microsoft.AspNetCore.Identity;
using StarEvents.Models; // Access to ApplicationUser

namespace StarEvents.Utilities
{
    public static class DbSeeder
    {
        // This is an extension method for IHost, which allows us to call it in Program.cs
        public static async Task SeedRolesAndAdminAsync(this IHost host)
        {
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

                    await SeedRolesAsync(roleManager);
                    await SeedAdminUserAsync(userManager);
                }
                catch (Exception ex)
                {
                    // Log the error
                    var logger = services.GetRequiredService<ILogger<Program>>(); // Get logger to log
                    logger.LogError(ex, "An error occurred while seeding the database.");
                }
            }
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            // Define the roles
            string[] roleNames = { "Admin", "EventOrganizer", "Customer" };

            foreach (var roleName in roleNames)
            {
                // Check if the role already exists
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    // Create the role
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }

        private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
        {
            // Check if the Admin user already exists
            if (await userManager.FindByEmailAsync("admin@test.com") == null)
            {
                // Create a new admin user
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@test.com",
                    Email = "admin@test.com",
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true // Confirm email immediately
                };

                // Create the user with a password
                // Note: Store this password securely (e.g., in appsettings.Development.json)
                // For this tutorial, we'll hardcode it.
                var result = await userManager.CreateAsync(adminUser, "Admin@123");

                if (result.Succeeded)
                {
                    // Assign the "Admin" role to the new user
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}