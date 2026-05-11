using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ModuleRepository : IModuleRepository
    {
        private readonly ISqlSugarClient _db;

        public ModuleRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<Module> GetByIdAsync(int id)
        {
            return await _db.Queryable<Module>()
                .Where(m => m.ID == id && m.IsDelete == false)
                .FirstAsync();
        }

        public async Task<Module> GetByModuleCodeAsync(string moduleCode)
        {
            return await _db.Queryable<Module>()
                .Where(m => m.ModuleCode == moduleCode && m.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<Module>> GetAllAsync()
        {
            return await _db.Queryable<Module>()
                .Where(m => m.IsDelete == false)
                .OrderBy(m => m.Sort)
                .ToListAsync();
        }

        public async Task<IEnumerable<Module>> GetByParentIdAsync(int? parentId)
        {
            return await _db.Queryable<Module>()
                .Where(m => m.ParentId == parentId && m.IsDelete == false)
                .OrderBy(m => m.Sort)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Module module)
        {
            return await _db.Insertable(module).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(Module module)
        {
            await _db.Updateable(module).ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<Module>()
                .SetColumns(m => m.IsDelete == true)
                .Where(m => m.ID == id)
                .ExecuteCommandAsync();
        }
    }
}