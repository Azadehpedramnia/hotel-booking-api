using HotelBooking.Application.DTOs;
using HotelBooking.Infrastructure.Persistence;
using HotelBooking.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Api.Controllers
{
    
    /// <summary>
    /// Provides endpoints for searching hotels and checking room availability.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class HotelsController : ControllerBase
    {

        /// <summary>
        /// The database context used to query hotel data.
        /// </summary>
        private readonly HotelBookingContext _ctx;

        /// <summary>
        /// Service for querying available rooms.
        /// </summary>
        private readonly IRoomQueryService _roomQuery;

        /// <summary>
        /// Initializes a new instance of the <see cref="HotelsController"/> class.
        /// </summary>
        /// <param name="ctx">The application's database context.</param>
        /// <param name="roomQuery">The room query service.</param>
        public HotelsController(HotelBookingContext ctx, IRoomQueryService roomQuery)
        {
            _ctx = ctx;
            _roomQuery = roomQuery;
        }

        /// <summary>
        /// Searches for a hotel by its name.
        /// </summary>
        /// <param name="name">The name of the hotel to search for.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>
        /// 200 OK with the hotel if found;
        /// 400 Bad Request if name is null or empty;
        /// 404 Not Found if no hotel matches the name.
        /// </returns>
        [HttpGet("search")] // ?name=xyz
        public async Task<IActionResult> FindByName([FromQuery] string name, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(name)) return BadRequest();
            var hotel = await _ctx.Hotels.FirstOrDefaultAsync(h => h.Name.ToLower() == name.ToLower(), ct);
            return hotel is null ? NotFound() : Ok(hotel);
        }


        /// <summary>
        /// Retrieves available rooms for a given hotel and date range that can accommodate the specified number of guests.
        /// </summary>
        /// <param name="hotelId">The unique identifier of the hotel.</param>
        /// <param name="guests">The number of guests to accommodate.</param>
        /// <param name="from">The start date (check-in).</param>
        /// <param name="to">The end date (check-out).</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>
        /// 200 OK with a list of available rooms;
        /// 400 Bad Request if guest count is not valid.
        /// </returns>
        [HttpGet("{hotelId:guid}/availability")] // ?guests=2&from=2025‑07‑31&to=2025‑08‑02
        public async Task<IActionResult> GetAvailability(Guid hotelId, [FromQuery] int guests, [FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken ct)
        {
            if (guests <= 0) return BadRequest("Guests must be > 0");
            var rooms = await _roomQuery.GetAvailableRoomsAsync(hotelId, from, to, guests, ct);
            var dto = rooms.Select(r => new RoomAvailabilityDto(r.Id, r.Number, r.Type, r.Capacity));
            return Ok(dto);
        }
    }
}
