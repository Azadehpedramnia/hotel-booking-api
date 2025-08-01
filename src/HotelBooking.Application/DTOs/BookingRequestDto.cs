using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Application.DTOs
{
    /// <summary>
    /// Represents a request to book a room at a hotel.
    /// </summary>
    /// <param name="HotelId">The unique identifier of the hotel.</param>
    /// <param name="Guests">The number of guests for the booking.</param>
    /// <param name="CheckIn">The check-in date.</param>
    /// <param name="CheckOut">The check-out date.</param>
    /// <param name="RoomId">Optional room ID to specify a preferred room.</param>

    public record BookingRequestDto
        (Guid HotelId, 
        int Guests, 
        DateOnly CheckIn, 
        DateOnly CheckOut,
        Guid? RoomId);
}
