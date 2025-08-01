using HotelBooking.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Application.DTOs
{
    /// <summary>
    /// Represents the availability details of a hotel room.
    /// </summary>
    /// <param name="RoomId">The unique identifier of the room.</param>
    /// <param name="Number">The room number.</param>
    /// <param name="Type">The type of the room (e.g., Single, Double, Deluxe).</param>
    /// <param name="Capacity">The maximum number of guests the room can accommodate.</param>
    public record RoomAvailabilityDto(Guid RoomId, int Number, RoomType Type, int Capacity);
}
