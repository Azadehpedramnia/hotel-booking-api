using HotelBooking.Infrastructure.Seed;
using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.Api.Controllers
{
    /// <summary>
    /// Provides endpoints for administrative operations like seeding and resetting the database.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {

        /// <summary>
        /// Service responsible for database seeding and resetting.
        /// </summary>
        private readonly IDataSeeder _seeder;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminController"/> class.
        /// </summary>
        /// <param name="seeder">The data seeder service.</param>
        public AdminController(IDataSeeder seeder) => _seeder = seeder;

        /// <summary>
        /// Resets the database by deleting and recreating its schema.
        /// </summary>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>204 No Content response on success.</returns>
        [HttpPost("reset")]
        public async Task<IActionResult> Reset(CancellationToken ct)
        {
            await _seeder.ResetAsync(ct);
            return NoContent();
        }

        /// <summary>
        /// Seeds the database with initial test data.
        /// </summary>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>204 No Content response on success.</returns>
        [HttpPost("seed")]
        public async Task<IActionResult> Seed(CancellationToken ct)
        {
            await _seeder.SeedAsync(ct);
            return NoContent();
        }
    }
}
