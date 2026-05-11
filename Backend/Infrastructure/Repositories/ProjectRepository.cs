using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ISqlSugarClient _db;

        public ProjectRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<Project> GetByIdAsync(int id)
        {
            return await _db.Queryable<Project>()
                .Where(p => p.ID == id && p.IsDelete == false)
                .FirstAsync();
        }

        public async Task<Project> GetByProjectNoAsync(string projectNo)
        {
            return await _db.Queryable<Project>()
                .Where(p => p.ProjectNo == projectNo && p.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _db.Queryable<Project>()
                .Where(p => p.IsDelete == false)
                .OrderBy(p => p.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetByStatusAsync(string status)
        {
            return await _db.Queryable<Project>()
                .Where(p => p.Status == status && p.IsDelete == false)
                .OrderBy(p => p.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetByCustomerIdAsync(int customerId)
        {
            return await _db.Queryable<Project>()
                .Where(p => p.CustomerId == customerId && p.IsDelete == false)
                .OrderBy(p => p.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetByResponsiblePersonAsync(string responsiblePerson)
        {
            return await _db.Queryable<Project>()
                .Where(p => p.ResponsiblePerson == responsiblePerson && p.IsDelete == false)
                .OrderBy(p => p.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> SearchAsync(string keyword)
        {
            return await _db.Queryable<Project>()
                .Where(p => p.IsDelete == false &&
                    (p.ProjectName.Contains(keyword) || p.ProjectNo.Contains(keyword)))
                .OrderBy(p => p.CreateTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Project project)
        {
            return await _db.Insertable(project).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(Project project)
        {
            await _db.Updateable(project).ExecuteCommandAsync();
        }

        public async Task ArchiveAsync(int id)
        {
            await _db.Updateable<Project>()
                .SetColumns(p => p.IsArchived == true)
                .SetColumns(p => p.ArchiveTime == DateTime.Now)
                .Where(p => p.ID == id)
                .ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<Project>()
                .SetColumns(p => p.IsDelete == true)
                .Where(p => p.ID == id)
                .ExecuteCommandAsync();
        }
    }
}