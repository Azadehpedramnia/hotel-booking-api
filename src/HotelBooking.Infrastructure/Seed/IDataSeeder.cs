using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBooking.Infrastructure.Seed
{
    /// <summary>
    /// Defines methods for seeding and resetting the hotel booking database.
    /// </summary>
    public interface IDataSeeder
    {
        /// <summary>
        /// Populates the database with initial test data, such as hotels and rooms.
        /// Should be idempotent (only seeds if data is not already present).
        /// </summary>
        /// <param name="ct">Optional cancellation token for the async operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task SeedAsync(CancellationToken ct = default);

        /// <summary>
        /// Deletes and recreates the database to reset it to a clean state.
        /// </summary>
        /// <param name="ct">Optional cancellation token for the async operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ResetAsync(CancellationToken ct = default);
    }
}
