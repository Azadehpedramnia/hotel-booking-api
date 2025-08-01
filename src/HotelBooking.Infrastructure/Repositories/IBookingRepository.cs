using HotelBooking.Domain.Entities;


namespace HotelBooking.Infrastructure.Repositories
{
    /// <summary>
    /// Defines repository operations specific to <see cref="Booking"/> entities.
    /// Extends the generic <see cref="IRepository{T}"/> interface.
    /// </summary>
    public interface IBookingRepository : IRepository<Booking>
    {
        /// <summary>
        /// Retrieves a booking by its unique reference code, including associated room and hotel data.
        /// </summary>
        /// <param name="reference">The booking reference code.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>The matching booking if found; otherwise, null.</returns>
        Task<Booking?> GetByReferenceAsync(string reference, CancellationToken ct = default);

        /// <summary>
        /// Determines whether the provided reference code is unique across all bookings.
        /// </summary>
        /// <param name="reference">The booking reference code to check.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>True if the reference is unique; otherwise, false.</returns>
        Task<bool> IsReferenceUniqueAsync(string reference, CancellationToken ct = default);
    }
}
