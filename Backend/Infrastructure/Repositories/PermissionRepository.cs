using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly ISqlSugarClient _db;

        public PermissionRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<Permission> GetByIdAsync(int id)
        {
            return await _db.Queryable<Permission>()
                .Where(p => p.ID == id && p.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<Permission>> GetByRoleIdAsync(int roleId)
        {
            return await _db.Queryable<Permission>()
                .Where(p => p.RoleId == roleId && p.IsDelete == false)
                .OrderBy(p => p.Sort)
                .ToListAsync();
        }

        public async Task<IEnumerable<Permission>> GetByModuleIdAsync(int moduleId)
        {
            return await _db.Queryable<Permission>()
                .Where(p => p.ModuleId == moduleId && p.IsDelete == false)
                .OrderBy(p => p.Sort)
                .ToListAsync();
        }

        public async Task<IEnumerable<Permission>> GetAllAsync()
        {
            return await _db.Queryable<Permission>()
                .Where(p => p.IsDelete == false)
                .OrderBy(p => p.Sort)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Permission permission)
        {
            return await _db.Insertable(permission).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(Permission permission)
        {
            await _db.Updateable(permission).ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<Permission>()
                .SetColumns(p => p.IsDelete == true)
                .Where(p => p.ID == id)
                .ExecuteCommandAsync();
        }

        public async Task DeleteByRoleIdAsync(int roleId)
        {
            await _db.Updateable<Permission>()
                .SetColumns(p => p.IsDelete == true)
                .Where(p => p.RoleId == roleId)
                .ExecuteCommandAsync();
        }
    }
}