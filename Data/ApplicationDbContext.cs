using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Models;

namespace FlightBookingSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Airline> Airlines { get; set; }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // -----------------------
            // Limit Identity column lengths for MySQL
            // -----------------------
            builder.Entity<ApplicationUser>(b =>
            {
                b.Property(u => u.Id).HasMaxLength(191);
            });

            builder.Entity<IdentityRole>(b =>
            {
                b.Property(r => r.Id).HasMaxLength(191);
            });

            builder.Entity<IdentityUserLogin<string>>(b =>
            {
                b.Property(l => l.LoginProvider).HasMaxLength(191);
                b.Property(l => l.ProviderKey).HasMaxLength(191);
            });

            builder.Entity<IdentityUserToken<string>>(b =>
            {
                b.Property(t => t.LoginProvider).HasMaxLength(191);
                b.Property(t => t.Name).HasMaxLength(191);
            });

            builder.Entity<IdentityUserRole<string>>(b =>
            {
                b.Property(r => r.UserId).HasMaxLength(191);
                b.Property(r => r.RoleId).HasMaxLength(191);
            });

            // -----------------------
            // Configure relationships
            // -----------------------
            builder.Entity<Airline>()
                .HasMany(a => a.Aircrafts)
                .WithOne(ac => ac.Airline)
                .HasForeignKey(ac => ac.AirlineId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Airline>()
                .HasMany(a => a.Flights)
                .WithOne(f => f.Airline)
                .HasForeignKey(f => f.AirlineId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Aircraft>()
                .HasMany(ac => ac.Flights)
                .WithOne(f => f.Aircraft)
                .HasForeignKey(f => f.AircraftId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Flight>()
                .HasMany(f => f.Seats)
                .WithOne(s => s.Flight)
                .HasForeignKey(s => s.FlightId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Flight>()
                .HasMany(f => f.Bookings)
                .WithOne(b => b.Flight)
                .HasForeignKey(b => b.FlightId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .HasMany(u => u.Bookings)
                .WithOne(b => b.User)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // -----------------------
            // Indexes for performance
            // -----------------------
            builder.Entity<Flight>()
                .HasIndex(f => f.FlightNumber);

            builder.Entity<Flight>()
                .HasIndex(f => new { f.Origin, f.Destination, f.DepartureTime });

            builder.Entity<Seat>()
                .HasIndex(s => new { s.FlightId, s.SeatNumber })
                .IsUnique();

            builder.Entity<Booking>()
                .HasIndex(b => b.UserId);
        }
    }
}
