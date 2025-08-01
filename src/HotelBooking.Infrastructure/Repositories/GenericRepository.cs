using HotelBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace HotelBooking.Infrastructure.Repositories
{
    /// <summary>
    /// Provides generic repository functionality for basic CRUD operations.
    /// </summary>
    /// <typeparam name="T">The type of the entity.</typeparam>
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        /// <summary>
        /// The database context used to access data.
        /// </summary>
        protected readonly HotelBookingContext _ctx;

        /// <summary>
        /// The DbSet representing the entity type.
        /// </summary>
        protected readonly DbSet<T> _dbSet;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericRepository{T}"/> class.
        /// </summary>
        /// <param name="ctx">The database context.</param>
        public GenericRepository(HotelBookingContext ctx)
        {
            _ctx = ctx;
            _dbSet = ctx.Set<T>();
        }


        /// <summary>
        /// Retrieves an entity by its unique identifier.
        /// </summary>
        /// <param name="id">The ID of the entity.</param>
        /// <param name="ct">Optional cancellation token.</param>
        /// <returns>The entity if found; otherwise, null.</returns>
        public async Task<T?> GetAsync(Guid id, CancellationToken ct = default) =>
            await _dbSet.FindAsync(new object[] { id }, ct);

        /// <summary>
        /// Adds a new entity to the database context.
        /// </summary>
        /// <param name="entity">The entity to add.</param>
        /// <param name="ct">Optional cancellation token.</param>
        public async Task AddAsync(T entity, CancellationToken ct = default) => await _dbSet.AddAsync(entity, ct);

        /// <summary>
        /// Removes an entity from the database context.
        /// </summary>
        /// <param name="entity">The entity to remove.</param>
        public void Remove(T entity) => _dbSet.Remove(entity);
    }
}
