using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class FollowRecordRepository : IFollowRecordRepository
    {
        private readonly ISqlSugarClient _db;

        public FollowRecordRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<FollowRecord> GetByIdAsync(int id)
        {
            return await _db.Queryable<FollowRecord>()
                .Where(r => r.ID == id && r.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<FollowRecord>> GetByCustomerIdAsync(int customerId)
        {
            return await _db.Queryable<FollowRecord>()
                .Where(r => r.CustomerId == customerId && r.IsDelete == false)
                .OrderBy(r => r.FollowTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<FollowRecord>> GetByUserIdAsync(string userId)
        {
            return await _db.Queryable<FollowRecord>()
                .Where(r => r.FollowUser == userId && r.IsDelete == false)
                .OrderBy(r => r.FollowTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<FollowRecord>> GetAllAsync()
        {
            return await _db.Queryable<FollowRecord>()
                .Where(r => r.IsDelete == false)
                .OrderBy(r => r.FollowTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<int> AddAsync(FollowRecord record)
        {
            return await _db.Insertable(record).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(FollowRecord record)
        {
            await _db.Updateable(record).ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<FollowRecord>()
                .SetColumns(r => r.IsDelete == true)
                .Where(r => r.ID == id)
                .ExecuteCommandAsync();
        }
    }
}