using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class FeedbackRepository : IFeedbackRepository
    {
        private readonly ISqlSugarClient _db;

        public FeedbackRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<Feedback> GetByIdAsync(int id)
        {
            return await _db.Queryable<Feedback>()
                .Where(f => f.ID == id && f.IsDelete == false)
                .FirstAsync();
        }

        public async Task<Feedback> GetByFeedbackNoAsync(string feedbackNo)
        {
            return await _db.Queryable<Feedback>()
                .Where(f => f.FeedbackNo == feedbackNo && f.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<Feedback>> GetAllAsync()
        {
            return await _db.Queryable<Feedback>()
                .Where(f => f.IsDelete == false)
                .OrderBy(f => f.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Feedback>> GetByProjectIdAsync(int projectId)
        {
            return await _db.Queryable<Feedback>()
                .Where(f => f.ProjectId == projectId && f.IsDelete == false)
                .OrderBy(f => f.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Feedback>> GetByStatusAsync(string status)
        {
            return await _db.Queryable<Feedback>()
                .Where(f => f.Status == status && f.IsDelete == false)
                .OrderBy(f => f.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Feedback>> GetByPriorityAsync(string priority)
        {
            return await _db.Queryable<Feedback>()
                .Where(f => f.Priority == priority && f.IsDelete == false)
                .OrderBy(f => f.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Feedback>> SearchAsync(string keyword)
        {
            return await _db.Queryable<Feedback>()
                .Where(f => f.IsDelete == false && f.FeedbackContent.Contains(keyword))
                .OrderBy(f => f.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Feedback feedback)
        {
            return await _db.Insertable(feedback).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(Feedback feedback)
        {
            await _db.Updateable(feedback).ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<Feedback>()
                .SetColumns(f => f.IsDelete == true)
                .Where(f => f.ID == id)
                .ExecuteCommandAsync();
        }
    }
}