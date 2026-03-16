using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjectfour.Domain.Entities;

namespace ModernApiProjectfour.Domain.Repositories
{
    /// <summary>
    /// Repository interface for News entity operations
    /// </summary>
    public interface INewsRepository
    {
        /// <summary>
        /// Retrieves a news item by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the news item</param>
        /// <returns>The news item if found, null otherwise</returns>
        Task<News?> GetByIdAsync(int id);

        /// <summary>
        /// Retrieves all news items
        /// </summary>
        /// <returns>A collection of all news items</returns>
        Task<IEnumerable<News>> GetAllAsync();

        /// <summary>
        /// Adds a new news item to the repository
        /// </summary>
        /// <param name="news">The news item to add</param>
        /// <returns>The added news item with generated identifier</returns>
        Task<News> AddAsync(News news);

        /// <summary>
        /// Updates an existing news item
        /// </summary>
        /// <param name="news">The news item with updated information</param>
        /// <returns>The updated news item</returns>
        Task<News> UpdateAsync(News news);

        /// <summary>
        /// Deletes a news item by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the news item to delete</param>
        /// <returns>True if deletion was successful, false otherwise</returns>
        Task<bool> DeleteAsync(int id);
    }
}
