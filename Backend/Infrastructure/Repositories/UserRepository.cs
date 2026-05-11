using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ISqlSugarClient _db;

        public UserRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _db.Queryable<User>()
                .Where(u => u.ID == id && u.IsDelete == false)
                .FirstAsync();
        }

        public async Task<User> GetByUserNameAsync(string userName)
        {
            return await _db.Queryable<User>()
                .Where(u => u.UserName == userName && u.IsDelete == false)
                .FirstAsync();
        }

        public async Task<User> GetByPhoneAsync(string phone)
        {
            return await _db.Queryable<User>()
                .Where(u => u.Phone == phone && u.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _db.Queryable<User>()
                .Where(u => u.IsDelete == false)
                .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetByRoleIdAsync(int roleId)
        {
            return await _db.Queryable<User>()
                .Where(u => u.RoleId == roleId && u.IsDelete == false)
                .ToListAsync();
        }

        public async Task<IEnumerable<User>> SearchAsync(string keyword)
        {
            return await _db.Queryable<User>()
                .Where(u => u.IsDelete == false &&
                    (u.UserName.Contains(keyword) || u.RealName.Contains(keyword)))
                .ToListAsync();
        }

        public async Task<int> AddAsync(User user)
        {
            return await _db.Insertable(user).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(User user)
        {
            await _db.Updateable(user).ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<User>()
                .SetColumns(u => u.IsDelete == true)
                .Where(u => u.ID == id)
                .ExecuteCommandAsync();
        }

        public async Task<bool> ExistsByUserNameAsync(string userName)
        {
            return await _db.Queryable<User>()
                .AnyAsync(u => u.UserName == userName && u.IsDelete == false);
        }

        public async Task<bool> ExistsByPhoneAsync(string phone)
        {
            return await _db.Queryable<User>()
                .AnyAsync(u => u.Phone == phone && u.IsDelete == false);
        }
    }
}