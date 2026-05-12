using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IPermissionRepository
    {
        Task<Permission> GetByIdAsync(int id);
        Task<IEnumerable<Permission>> GetByRoleIdAsync(int roleId);
        Task<IEnumerable<Permission>> GetByModuleIdAsync(int moduleId);
        Task<IEnumerable<Permission>> GetAllAsync();
        Task<int> AddAsync(Permission permission);
        Task UpdateAsync(Permission permission);
        Task DeleteAsync(int id);
        Task DeleteByRoleIdAsync(int roleId);
    }
}