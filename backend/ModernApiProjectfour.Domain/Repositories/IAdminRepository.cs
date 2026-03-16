using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjectfour.Domain.Entities;

namespace ModernApiProjectfour.Domain.Repositories
{
    public interface IAdminRepository
    {
        Task<Admin?> GetByIdAsync(int id);
        Task<IEnumerable<Admin>> GetAllAsync();
        Task<Admin> AddAsync(Admin admin);
        Task<Admin> UpdateAsync(Admin admin);
        Task<bool> DeleteAsync(int id);
    }
}
