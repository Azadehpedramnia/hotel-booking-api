using HotelBooking.Application.DTOs;
using HotelBooking.Domain.Entities;
using System.Security.Cryptography;
using HotelBooking.Infrastructure.Repositories;
using HotelBooking.Infrastructure.Persistence;


namespace HotelBooking.Application.Services
{
    /// <summary>
    /// Provides booking functionality, including validating requests,
    /// checking room availability, and creating new bookings.
    /// </summary>
    public class BookingService : IBookingService
    {
        /// <summary>
        /// The database context used to access and save hotel booking data.
        /// </summary>
        private readonly HotelBookingContext _ctx;

        /// <summary>
        /// Service for querying available hotel rooms based on criteria.
        /// </summary>
        private readonly IRoomQueryService _roomQuery;
        
        /// <summary>
        /// Repository for managing booking-related data operations.
        /// </summary>
        private readonly IBookingRepository _bookings;

        /// <summary>
        /// Initializes a new instance of the <see cref="BookingService"/> class.
        /// </summary>
        /// <param name="ctx">The application's database context.</param>
        /// <param name="roomQuery">The service used to query available rooms.</param>
        /// <param name="bookings">The repository used to handle bookings.</param>
        public BookingService(HotelBookingContext ctx, IRoomQueryService roomQuery, IBookingRepository bookings)
        {
            _ctx = ctx;
            _roomQuery = roomQuery;
            _bookings = bookings;
        }

        /// <summary>
        /// Attempts to create a new booking based on the provided request details.
        /// Validates room availability, guest count, and booking dates.
        /// </summary>
        /// <param name="dto">The booking request data.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>A DTO containing the details of the confirmed booking.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown if dates are invalid, room is not found, guest count exceeds capacity,
        /// or room is already booked.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown if no rooms are available for the given criteria.
        /// </exception>
        public async Task<BookingResponseDto> MakeBookingAsync(BookingRequestDto dto, CancellationToken ct = default)
        {
            // Validate date range
            if (dto.CheckOut <= dto.CheckIn)
                throw new ArgumentException("Check‑out date must be after check‑in.");
            // Find room: either user‑specified or first available
            Room room;
            if (dto.RoomId.HasValue)
            {
                room = await _ctx.Rooms.FindAsync(new object[] { dto.RoomId.Value }, ct)
                       ?? throw new ArgumentException("Room not found.");
                if (room.Capacity < dto.Guests)
                    throw new ArgumentException("Guests exceed room capacity.");
                if (room.Bookings.Any(b => b.Overlaps(dto.CheckIn, dto.CheckOut)))
                    throw new InvalidOperationException("Room already booked for selected dates.");
            }
            else
            {
                var available = await _roomQuery.GetAvailableRoomsAsync(dto.HotelId, dto.CheckIn, dto.CheckOut, dto.Guests, ct);
                room = available.FirstOrDefault() ?? throw new InvalidOperationException("No rooms available for requested criteria.");
            }
            // Generate unique reference
            var reference = await GenerateUniqueReferenceAsync(ct);
            var booking = new Booking(reference, room.Id, dto.CheckIn, dto.CheckOut, dto.Guests);
            await _bookings.AddAsync(booking, ct);
            await _ctx.SaveChangesAsync(ct);
            return new BookingResponseDto(reference, room.Id, room.Number, dto.CheckIn, dto.CheckOut, dto.Guests);
        }

        /// <summary>
        /// Generates a unique booking reference using a secure random byte sequence.
        /// </summary>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>A unique booking reference string.</returns>
        private async Task<string> GenerateUniqueReferenceAsync(CancellationToken ct)
        {
            while (true)
            {
                var bytes = RandomNumberGenerator.GetBytes(4);
                var reference = Convert.ToHexString(bytes);
                if (await _bookings.IsReferenceUniqueAsync(reference, ct))
                    return reference;
            }
        }
    }
}
