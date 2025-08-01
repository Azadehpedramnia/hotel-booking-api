using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace HotelBooking.Infrastructure.Repositories
{
    /// <summary>
    /// Implements logic to query available rooms based on hotel, date range, and guest requirements.
    /// </summary>
    public class RoomQueryService : IRoomQueryService
    {
        /// <summary>
        /// The database context used to access room and booking data.
        /// </summary>
        private readonly HotelBookingContext _ctx;

        /// <summary>
        /// Initializes a new instance of the <see cref="RoomQueryService"/> class.
        /// </summary>
        /// <param name="ctx">The database context.</param>
        public RoomQueryService(HotelBookingContext ctx) => _ctx = ctx;


        /// <summary>
        /// Retrieves a list of available rooms for a specified hotel, date range, and guest count.
        /// Only rooms that are not booked and meet the guest capacity are returned.
        /// </summary>
        /// <param name="hotelId">The ID of the hotel to search in.</param>
        /// <param name="start">The check-in date.</param>
        /// <param name="end">The check-out date (exclusive).</param>
        /// <param name="guests">The number of guests to accommodate.</param>
        /// <param name="ct">Optional cancellation token for async operation.</param>
        /// <returns>A read-only list of rooms that match the criteria and are available.</returns>
        public async Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(Guid hotelId, DateOnly start, DateOnly end, int guests, CancellationToken ct = default)
        {
            return _ctx.Rooms
                  .Include(r => r.Bookings)
                  .Where(r => r.HotelId == hotelId && r.Capacity >= guests)
                  .AsEnumerable() // switch to in-memory LINQ
                  .Where(r => r.Bookings.All(b => !b.Overlaps(start, end)))
                  .OrderBy(r => r.Type)
                  .ThenBy(r => r.Number)
                  .ToList();

        }
    }
}
