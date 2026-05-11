using Domain.Entities;
using Domain.Repositories;
using SqlSugar;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly ISqlSugarClient _db;

        public DocumentRepository(ISqlSugarClient db)
        {
            _db = db;
        }

        public async Task<Document> GetByIdAsync(int id)
        {
            return await _db.Queryable<Document>()
                .Where(d => d.ID == id && d.IsDelete == false)
                .FirstAsync();
        }

        public async Task<Document> GetByDocumentNoAsync(string documentNo)
        {
            return await _db.Queryable<Document>()
                .Where(d => d.DocumentNo == documentNo && d.IsDelete == false)
                .FirstAsync();
        }

        public async Task<IEnumerable<Document>> GetAllAsync()
        {
            return await _db.Queryable<Document>()
                .Where(d => d.IsDelete == false)
                .OrderBy(d => d.UploadTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetByProjectIdAsync(int projectId)
        {
            return await _db.Queryable<Document>()
                .Where(d => d.ProjectId == projectId && d.IsDelete == false)
                .OrderBy(d => d.UploadTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetByModuleIdAsync(int moduleId)
        {
            return await _db.Queryable<Document>()
                .Where(d => d.ModuleId == moduleId && d.IsDelete == false)
                .OrderBy(d => d.UploadTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> SearchAsync(string keyword)
        {
            return await _db.Queryable<Document>()
                .Where(d => d.IsDelete == false &&
                    (d.DocumentName.Contains(keyword) ||
                     d.DocumentNo.Contains(keyword)))
                .OrderBy(d => d.UploadTime, OrderByType.Desc)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Document document)
        {
            return await _db.Insertable(document).ExecuteReturnIdentityAsync();
        }

        public async Task UpdateAsync(Document document)
        {
            await _db.Updateable(document).ExecuteCommandAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _db.Updateable<Document>()
                .SetColumns(d => d.IsDelete == true)
                .Where(d => d.ID == id)
                .ExecuteCommandAsync();
        }

        public async Task<IEnumerable<DocumentVersion>> GetVersionsAsync(int documentId)
        {
            return await _db.Queryable<DocumentVersion>()
                .Where(v => v.DocumentId == documentId && v.IsDelete == false)
                .OrderBy(v => v.ModifyTime)
                .ToListAsync();
        }

        public async Task AddVersionAsync(DocumentVersion version)
        {
            await _db.Insertable(version).ExecuteCommandAsync();
        }
    }
}