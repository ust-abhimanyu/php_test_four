using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjectfour.Domain.Entities;

namespace ModernApiProjectfour.Domain.Repositories
{
    /// <summary>
    /// Repository interface for Course entity operations
    /// </summary>
    public interface ICourseRepository
    {
        /// <summary>
        /// Retrieves a course by its unique identifier
        /// </summary>
        /// <param name="id">The course identifier</param>
        /// <returns>The course entity if found, null otherwise</returns>
        Task<Course?> GetByIdAsync(int id);

        /// <summary>
        /// Retrieves all courses from the system
        /// </summary>
        /// <returns>A collection of all courses</returns>
        Task<IEnumerable<Course>> GetAllAsync();

        /// <summary>
        /// Adds a new course to the system
        /// </summary>
        /// <param name="course">The course entity to add</param>
        /// <returns>The added course entity with generated identifier</returns>
        Task<Course> AddAsync(Course course);

        /// <summary>
        /// Updates an existing course in the system
        /// </summary>
        /// <param name="course">The course entity with updated information</param>
        /// <returns>The updated course entity</returns>
        Task<Course> UpdateAsync(Course course);

        /// <summary>
        /// Deletes a course from the system
        /// </summary>
        /// <param name="id">The identifier of the course to delete</param>
        /// <returns>True if deletion was successful, false otherwise</returns>
        Task<bool> DeleteAsync(int id);
    }
}
