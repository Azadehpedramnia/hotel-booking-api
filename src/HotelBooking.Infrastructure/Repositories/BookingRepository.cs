using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace HotelBooking.Infrastructure.Repositories
{
    /// <summary>
    /// Provides data access functionality for hotel bookings.
    /// Inherits from a generic repository and implements booking-specific queries.
    /// </summary>
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BookingRepository"/> class.
        /// </summary>
        /// <param name="ctx">The database context used for booking data operations.</param>
        public BookingRepository(HotelBookingContext ctx) : base(ctx) { }

        /// <summary>
        /// Retrieves a booking by its reference code, including the associated room and hotel.
        /// </summary>
        /// <param name="reference">The unique booking reference code.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>The booking matching the reference, or null if not found.</returns>
        public async Task<Booking?> GetByReferenceAsync(string reference, CancellationToken ct = default) =>
            await _dbSet.Include(b => b.Room).ThenInclude(r => r.Hotel)
                        .FirstOrDefaultAsync(b => b.Reference == reference, ct);

        /// <summary>
        /// Checks whether a booking reference is unique.
        /// </summary>
        /// <param name="reference">The reference code to check for uniqueness.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>True if the reference does not exist; otherwise, false.</returns>
        public async Task<bool> IsReferenceUniqueAsync(string reference, CancellationToken ct = default) =>
            !await _dbSet.AnyAsync(b => b.Reference == reference, ct);
    }
}
