using HotelBooking.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Application.Services
{
    /// <summary>
    /// Defines operations for processing hotel room bookings.
    /// </summary>
    public interface IBookingService
    {
        /// <summary>
        /// Attempts to create a booking based on the provided request data.
        /// Validates availability, guest count, and booking rules.
        /// </summary>
        /// <param name="dto">The booking request details.</param>
        /// <param name="ct">An optional cancellation token.</param>
        /// <returns>A <see cref="BookingResponseDto"/> containing confirmed booking information.</returns>
        Task<BookingResponseDto> MakeBookingAsync(BookingRequestDto dto, CancellationToken ct = default);
    }
}
