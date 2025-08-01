using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Domain.Entities
{
    /// <summary>
    /// Represents a hotel that contains a collection of rooms.
    /// </summary>
    public class Hotel
    {
        /// <summary>
        /// The unique identifier of the hotel.
        /// </summary>
        public Guid Id { get; private set; } = Guid.NewGuid();


        /// <summary>
        /// The name of the hotel.
        /// </summary>
        public string Name { get; private set; } = string.Empty;

        /// <summary>
        /// The collection of rooms available in the hotel.
        /// </summary>
        public ICollection<Room> Rooms { get; } = new List<Room>();

        /// <summary>
        /// Required constructor for Entity Framework Core.
        /// </summary>
        private Hotel() { /* EF Core */ }

        /// <summary>
        /// Initializes a new instance of the <see cref="Hotel"/> class with the specified name.
        /// </summary>
        /// <param name="name">The name of the hotel.</param>
        public Hotel(string name) => Name = name.Trim();
    }
}
