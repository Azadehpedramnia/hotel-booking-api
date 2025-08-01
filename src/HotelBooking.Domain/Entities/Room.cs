using HotelBooking.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Domain.Entities
{
    /// <summary>
    /// Represents a room within a hotel, including its type, number, and capacity.
    /// </summary>
    public class Room
    {
        /// <summary>
        /// The unique identifier of the room.
        /// </summary>
        public Guid Id { get; private set; } = Guid.NewGuid();

        /// <summary>
        /// The room number within the hotel.
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// The type of the room (Single, Double, or Deluxe).
        /// </summary>
        public RoomType Type { get; private set; }

        /// <summary>
        /// The maximum number of guests the room can accommodate based on its type.
        /// </summary>
        public int Capacity { get; private set; }

        /// <summary>
        /// The ID of the hotel this room belongs to.
        /// </summary>
        public Guid HotelId { get; private set; }
       
        /// <summary>
        /// Navigation property to the hotel this room belongs to.
        /// </summary>
        public Hotel Hotel { get; private set; } = null!;

        /// <summary>
        /// The list of bookings associated with this room.
        /// </summary>
        public ICollection<Booking> Bookings { get; } = new List<Booking>();

        /// <summary>
        /// Required constructor for Entity Framework Core.
        /// </summary>
        private Room() { /* EF Core */ }

        /// <summary>
        /// Initializes a new instance of the <see cref="Room"/> class with the specified number, type, and hotel ID.
        /// </summary>
        /// <param name="number">The room number.</param>
        /// <param name="type">The room type (Single, Double, Deluxe).</param>
        /// <param name="hotelId">The ID of the hotel the room belongs to.</param>
        public Room(int number, RoomType type, Guid hotelId)
        {
            Number = number;
            Type = type;
            HotelId = hotelId;
            Capacity = type switch
            {
                RoomType.Single => 1,
                RoomType.Double => 2,
                RoomType.Deluxe => 4,
                _ => 1
            };
        }
    }
}
