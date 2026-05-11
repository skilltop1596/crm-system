using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IProjectRepository
    {
        Task<Project> GetByIdAsync(int id);
        Task<Project> GetByProjectNoAsync(string projectNo);
        Task<IEnumerable<Project>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Project>> GetByResponsiblePersonAsync(string responsiblePerson);
        Task<IEnumerable<Project>> GetByStatusAsync(string status);
        Task<IEnumerable<Project>> GetAllAsync();
        Task<IEnumerable<Project>> SearchAsync(string keyword);
        Task<int> AddAsync(Project project);
        Task UpdateAsync(Project project);
        Task DeleteAsync(int id);
        Task ArchiveAsync(int id);
    }
}