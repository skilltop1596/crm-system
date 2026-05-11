using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IFollowRecordRepository
    {
        Task<FollowRecord> GetByIdAsync(int id);
        Task<IEnumerable<FollowRecord>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<FollowRecord>> GetByUserIdAsync(string userId);
        Task<IEnumerable<FollowRecord>> GetAllAsync();
        Task<int> AddAsync(FollowRecord record);
        Task UpdateAsync(FollowRecord record);
        Task DeleteAsync(int id);
    }
}