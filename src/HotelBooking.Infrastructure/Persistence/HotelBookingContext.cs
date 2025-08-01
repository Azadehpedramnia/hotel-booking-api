using HotelBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace HotelBooking.Infrastructure.Persistence
{
    /// <summary>
    /// Represents the Entity Framework Core database context for the hotel booking system.
    /// Provides access to Hotels, Rooms, and Bookings.
    /// </summary>
    public class HotelBookingContext : DbContext
    {
        /// <summary>
        /// Gets the DbSet of hotels.
        /// </summary>
        public DbSet<Hotel> Hotels => Set<Hotel>();

        /// <summary>
        /// Gets the DbSet of rooms.
        /// </summary>
        public DbSet<Room> Rooms => Set<Room>();

        /// <summary>
        /// Gets the DbSet of bookings.
        /// </summary>
        public DbSet<Booking> Bookings => Set<Booking>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HotelBookingContext"/> class with the specified options.
        /// </summary>
        /// <param name="options">The options to configure the context.</param>
        public HotelBookingContext(DbContextOptions<HotelBookingContext> options) : base(options) { }


        /// <summary>
        /// Configures the model by applying entity constraints such as unique indexes.
        /// </summary>
        /// <param name="b">The model builder used to configure entity mappings.</param>
        protected override void OnModelCreating(ModelBuilder b)
        {
            // Ensure hotel names are unique
            b.Entity<Hotel>().HasIndex(h => h.Name).IsUnique();

            // Ensure booking references are unique
            b.Entity<Booking>().HasIndex(bk => bk.Reference).IsUnique();

            // Ensure each room number is unique within a hotel
            b.Entity<Room>().HasIndex(r => new { r.HotelId, r.Number }).IsUnique();
            
            base.OnModelCreating(b);
        }
    }
}
