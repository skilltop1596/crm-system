using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IFeedbackRepository
    {
        Task<Feedback> GetByIdAsync(int id);
        Task<Feedback> GetByFeedbackNoAsync(string feedbackNo);
        Task<IEnumerable<Feedback>> GetByProjectIdAsync(int projectId);
        Task<IEnumerable<Feedback>> GetByStatusAsync(string status);
        Task<IEnumerable<Feedback>> GetByPriorityAsync(string priority);
        Task<IEnumerable<Feedback>> GetAllAsync();
        Task<IEnumerable<Feedback>> SearchAsync(string keyword);
        Task<int> AddAsync(Feedback feedback);
        Task UpdateAsync(Feedback feedback);
        Task DeleteAsync(int id);
    }
}