using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StarEvents.Models; // <-- Add this to access your models

namespace StarEvents.Data
{
    // Make sure it inherits from IdentityDbContext<ApplicationUser>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Add DbSet for each of your new models
        // These will become tables in the database
        public DbSet<Event> Events { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<DiscountCode> DiscountCodes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // This is a good place for "fluent API" configuration
            // For example, setting up cascade delete behavior or complex keys.
            // Let's set up the relationships for the user models.

            // A customer can have many bookings
            builder.Entity<ApplicationUser>()
                .HasMany(u => u.Bookings)
                .WithOne(b => b.Customer)
                .HasForeignKey(b => b.CustomerId);

            // An organizer can have many events
            builder.Entity<ApplicationUser>()
                .HasMany(u => u.OrganizedEvents)
                .WithOne(e => e.Organizer)
                .HasForeignKey(e => e.OrganizerId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting an organizer if they have events

            // --- ADD THIS LINE ---
            builder.Entity<Booking>()
                .HasOne(b => b.DiscountCode)
                .WithMany(d => d.Bookings)
                .HasForeignKey(b => b.DiscountCodeId)
                .OnDelete(DeleteBehavior.SetNull); // If a code is deleted, don't delete the booking

            builder.Entity<DiscountCode>()
                .HasOne(d => d.Event) // A discount code has one optional event
                .WithMany(e => e.DiscountCodes) // An event has many discount codes
                .HasForeignKey(d => d.EventId) // The foreign key is EventId
                .IsRequired(false) // This makes the EventId optional
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}