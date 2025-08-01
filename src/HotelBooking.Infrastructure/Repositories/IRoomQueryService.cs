using HotelBooking.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Infrastructure.Repositories
{
    /// <summary>
    /// Defines a service for querying room availability within a hotel.
    /// </summary>
    public interface IRoomQueryService
    {
        /// <summary>
        /// Retrieves a list of rooms available for a given hotel, date range, and guest count.
        /// </summary>
        /// <param name="hotelId">The unique identifier of the hotel.</param>
        /// <param name="start">The check-in date.</param>
        /// <param name="end">The check-out date (exclusive).</param>
        /// <param name="guests">The number of guests to accommodate.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>A read-only list of available rooms that meet the criteria.</returns>
        Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(Guid hotelId, DateOnly start, DateOnly end, int guests, CancellationToken ct = default);
    }
}
