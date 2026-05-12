using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IDocumentRepository
    {
        Task<Document> GetByIdAsync(int id);
        Task<Document> GetByDocumentNoAsync(string documentNo);
        Task<IEnumerable<Document>> GetByProjectIdAsync(int projectId);
        Task<IEnumerable<Document>> GetByModuleIdAsync(int moduleId);
        Task<IEnumerable<Document>> GetAllAsync();
        Task<IEnumerable<Document>> SearchAsync(string keyword);
        Task<int> AddAsync(Document document);
        Task UpdateAsync(Document document);
        Task DeleteAsync(int id);
        Task<IEnumerable<DocumentVersion>> GetVersionsAsync(int documentId);
        Task AddVersionAsync(DocumentVersion version);
    }
}