using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IModuleRepository
    {
        Task<Module> GetByIdAsync(int id);
        Task<Module> GetByModuleCodeAsync(string moduleCode);
        Task<IEnumerable<Module>> GetByParentIdAsync(int? parentId);
        Task<IEnumerable<Module>> GetAllAsync();
        Task<int> AddAsync(Module module);
        Task UpdateAsync(Module module);
        Task DeleteAsync(int id);
    }
}