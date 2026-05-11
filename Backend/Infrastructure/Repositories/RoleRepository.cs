using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ISqlSugarClient _db;

        public RoleRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<Role> GetByIdAsync(int id)
        {
            return await _db.Queryable<Role>()
                .Where(r => r.ID == id && r.IsDelete == false)
                .FirstAsync();
        }

        public async Task<Role> GetByRoleCodeAsync(string roleCode)
        {
            return await _db.Queryable<Role>()
                .Where(r => r.RoleCode == roleCode && r.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            return await _db.Queryable<Role>()
                .Where(r => r.IsDelete == false)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Role role)
        {
            return await _db.Insertable(role).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(Role role)
        {
            await _db.Updateable(role).ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<Role>()
                .SetColumns(r => r.IsDelete == true)
                .Where(r => r.ID == id)
                .ExecuteCommandAsync();
        }
    }
}