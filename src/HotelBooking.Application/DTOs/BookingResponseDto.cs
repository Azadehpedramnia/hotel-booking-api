using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Application.DTOs
{
    /// <summary>
    /// Represents the details of a confirmed booking.
    /// </summary>
    /// <param name="Reference">The unique booking reference number.</param>
    /// <param name="RoomId">The ID of the booked room.</param>
    /// <param name="RoomNumber">The room number assigned to the booking.</param>
    /// <param name="CheckIn">The check-in date for the booking.</param>
    /// <param name="CheckOut">The check-out date for the booking.</param>
    /// <param name="Guests">The number of guests included in the booking.</param>

    public record BookingResponseDto
        (string Reference,
        Guid RoomId,
        int RoomNumber, 
        DateOnly CheckIn, 
        DateOnly CheckOut,
        int Guests);
}
