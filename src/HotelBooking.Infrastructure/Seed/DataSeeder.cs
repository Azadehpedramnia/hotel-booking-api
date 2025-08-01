using HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;
using HotelBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace HotelBooking.Infrastructure.Seed
{
    /// <summary>
    /// Provides methods for resetting and seeding the hotel booking database with initial test data.
    /// </summary>
    public class DataSeeder : IDataSeeder
    {
        /// <summary>
        /// The database context used to interact with the data store.
        /// </summary>
        private readonly HotelBookingContext _ctx;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataSeeder"/> class.
        /// </summary>
        /// <param name="ctx">The application's database context.</param>
        public DataSeeder(HotelBookingContext ctx) => _ctx = ctx;

        /// <summary>
        /// Deletes and recreates the database to reset its state.
        /// </summary>
        /// <param name="ct">Optional cancellation token for the async operation.</param>
        public async Task ResetAsync(CancellationToken ct = default)
        {
            await _ctx.Database.EnsureDeletedAsync(ct);
            await _ctx.Database.EnsureCreatedAsync(ct);
        }


        /// <summary>
        /// Seeds the database with one hotel and six rooms (two of each room type).
        /// Skips seeding if hotels already exist.
        /// </summary>
        /// <param name="ct">Optional cancellation token for the async operation.</param>
        public async Task SeedAsync(CancellationToken ct = default)
        {
            if (await _ctx.Hotels.AnyAsync(ct)) return; // Already seeded
            var hotel = new Hotel("Ground");
            _ctx.Hotels.Add(hotel);
            var roomTypes = new[] { RoomType.Single, RoomType.Double, RoomType.Deluxe };
            var number = 101;
            foreach (var type in roomTypes)
            {
                for (var i = 0; i < 2; i++)
                    _ctx.Rooms.Add(new Room(number++, type, hotel.Id));
            }
            await _ctx.SaveChangesAsync(ct);
        }
    }
}
