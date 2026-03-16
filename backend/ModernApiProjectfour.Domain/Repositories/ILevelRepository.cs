using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjectfour.Domain.Entities;

namespace ModernApiProjectfour.Domain.Repositories
{
    public interface ILevelRepository
    {
        Task<Level?> GetByIdAsync(int id);
        Task<IEnumerable<Level>> GetAllAsync();
        Task<Level> AddAsync(Level level);
        Task<Level> UpdateAsync(Level level);
        Task<bool> DeleteAsync(int id);
    }
}
