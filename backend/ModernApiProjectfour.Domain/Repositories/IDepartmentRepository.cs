using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjectfour.Domain.Entities;

namespace ModernApiProjectfour.Domain.Repositories
{
    /// <summary>
    /// Repository interface for Department entity operations.
    /// </summary>
    public interface IDepartmentRepository
    {
        /// <summary>
        /// Retrieves a department by its unique identifier.
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <returns>The department entity if found; otherwise, null.</returns>
        Task<Department?> GetByIdAsync(int id);

        /// <summary>
        /// Retrieves all departments.
        /// </summary>
        /// <returns>A collection of all department entities.</returns>
        Task<IEnumerable<Department>> GetAllAsync();

        /// <summary>
        /// Adds a new department to the repository.
        /// </summary>
        /// <param name="department">The department entity to add.</param>
        /// <returns>The added department entity with generated identifier.</returns>
        Task<Department> AddAsync(Department department);

        /// <summary>
        /// Updates an existing department in the repository.
        /// </summary>
        /// <param name="department">The department entity with updated values.</param>
        /// <returns>The updated department entity.</returns>
        Task<Department> UpdateAsync(Department department);

        /// <summary>
        /// Deletes a department from the repository.
        /// </summary>
        /// <param name="id">The identifier of the department to delete.</param>
        /// <returns>True if the department was deleted; otherwise, false.</returns>
        Task<bool> DeleteAsync(int id);
    }
}
