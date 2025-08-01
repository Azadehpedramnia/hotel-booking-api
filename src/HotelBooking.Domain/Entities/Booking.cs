using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Domain.Entities
{
    /// <summary>
    /// Represents a booking made for a hotel room.
    /// </summary>
    public class Booking
    {
        /// <summary>
        /// The unique identifier of the booking.
        /// </summary>
        public Guid Id { get; private set; } = Guid.NewGuid();

        /// <summary>
        /// A unique reference code identifying the booking.
        /// </summary>
        public string Reference { get; private set; } = string.Empty;

        /// <summary>
        /// The ID of the room that has been booked.
        /// </summary>
        public Guid RoomId { get; private set; }

        /// <summary>
        /// Navigation property for the associated room.
        /// </summary>
        public Room Room { get; private set; } = null!;

        /// <summary>
        /// The check-in date of the booking.
        /// </summary>
        public DateOnly CheckIn { get; private set; }

        /// <summary>
        /// The check-out date of the booking (exclusive).
        /// </summary>
        public DateOnly CheckOut { get; private set; }

        /// <summary>
        /// The number of guests for the booking.
        /// </summary>
        public int Guests { get; private set; }

        /// <summary>
        /// Required constructor for Entity Framework Core.
        /// </summary>
        private Booking() { /* EF Core */ }


        /// <summary>
        /// Creates a new booking instance with the provided details.
        /// </summary>
        /// <param name="reference">A unique booking reference.</param>
        /// <param name="roomId">The ID of the room being booked.</param>
        /// <param name="checkIn">The check-in date.</param>
        /// <param name="checkOut">The check-out date (must be after check-in).</param>
        /// <param name="guests">The number of guests for the stay.</param>
        /// <exception cref="ArgumentException">Thrown if check-out is not after check-in.</exception>

        public Booking(string reference, Guid roomId, DateOnly checkIn, DateOnly checkOut, int guests)
        {
            if (checkOut <= checkIn)
                throw new ArgumentException("Check‑out must be after check‑in.");
            Reference = reference;
            RoomId = roomId;
            CheckIn = checkIn;
            CheckOut = checkOut;
            Guests = guests;
        }

        /// <summary>
        /// Determines whether the given date range overlaps with the booking's period.
        /// </summary>
        /// <param name="start">The start date to check.</param>
        /// <param name="end">The end date to check.</param>
        /// <returns>True if the range overlaps with this booking; otherwise, false.</returns>
        public bool Overlaps(DateOnly start, DateOnly end) => !(end <= CheckIn || start >= CheckOut);
    }
}
