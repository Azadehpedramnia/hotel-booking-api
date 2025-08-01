using HotelBooking.Application.DTOs;
using HotelBooking.Application.Services;
using HotelBooking.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers
{
    /// <summary>
    /// Provides endpoints for creating and retrieving hotel room bookings.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        /// <summary>
        /// Service for handling booking operations.
        /// </summary>
        private readonly IBookingService _svc;

        /// <summary>
        /// Repository for accessing booking data.
        /// </summary>
        private readonly IBookingRepository _repo;

        /// <summary>
        /// Initializes a new instance of the <see cref="BookingsController"/> class.
        /// </summary>
        /// <param name="svc">The booking service.</param>
        /// <param name="repo">The booking repository.</param>
        public BookingsController(IBookingService svc, IBookingRepository repo)
        {
            _svc = svc;
            _repo = repo;
        }


        /// <summary>
        /// Creates a new booking based on the given booking request.
        /// </summary>
        /// <param name="dto">The booking request data.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>
        /// 201 Created with booking details if successful,
        /// including a Location header pointing to the new resource.
        /// </returns>
        [HttpPost]
        public async Task<IActionResult> BookRoom([FromBody] BookingRequestDto dto, CancellationToken ct)
        {
            var result = await _svc.MakeBookingAsync(dto, ct);
            return CreatedAtAction(nameof(GetByReference), new { reference = result.Reference }, result);
        }

        /// <summary>
        /// Retrieves a booking by its unique reference.
        /// </summary>
        /// <param name="reference">The booking reference code.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>
        /// 200 OK with booking details if found;
        /// otherwise, 404 Not Found.
        /// </returns>
        [HttpGet("{reference}")]
        public async Task<IActionResult> GetByReference(string reference, CancellationToken ct)
        {
            var booking = await _repo.GetByReferenceAsync(reference, ct);
            return booking is null ? NotFound() : Ok(new BookingResponseDto(booking.Reference, booking.RoomId, booking.Room.Number, booking.CheckIn, booking.CheckOut, booking.Guests));
        }
    }
}
