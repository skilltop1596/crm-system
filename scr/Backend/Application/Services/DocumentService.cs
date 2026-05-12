using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IDocumentService
    {
        Task<DocumentResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<DocumentResponseDTO?>> GetAllAsync();
        Task<IEnumerable<DocumentResponseDTO?>> GetByProjectIdAsync(int projectId);
        Task<IEnumerable<DocumentResponseDTO?>> SearchAsync(string keyword);
        Task<int> CreateAsync(DocumentCreateDTO dto, string uploader);
        Task UpdateAsync(DocumentUpdateDTO dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<DocumentVersionDTO?>> GetVersionsAsync(int documentId);
    }

    public class DocumentService(IDocumentRepository documentRepository) : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository = documentRepository;

        public async Task<DocumentResponseDTO?> GetByIdAsync(int id)
        {
            var document = await _documentRepository.GetByIdAsync(id);
            return document is null ? null : MapToResponseDTO(document);
        }

        public async Task<IEnumerable<DocumentResponseDTO?>> GetAllAsync()
        {
            var documents = await _documentRepository.GetAllAsync();
            return documents.Select(d => d is null ? null : MapToResponseDTO(d));
        }

        public async Task<IEnumerable<DocumentResponseDTO?>> GetByProjectIdAsync(int projectId)
        {
            var documents = await _documentRepository.GetByProjectIdAsync(projectId);
            return documents.Select(d => d is null ? null : MapToResponseDTO(d));
        }

        public async Task<IEnumerable<DocumentResponseDTO?>> SearchAsync(string keyword)
        {
            var documents = await _documentRepository.SearchAsync(keyword);
            return documents.Select(d => d is null ? null : MapToResponseDTO(d));
        }

        public async Task<int> CreateAsync(DocumentCreateDTO dto, string uploader)
        {
            var document = new Document
            {
                DocumentNo = GenerateDocumentNo(),
                DocumentName = dto.DocumentName ?? string.Empty,
                ProjectId = dto.ProjectId,
                ModuleId = dto.ModuleId,
                DocumentType = dto.DocumentType ?? string.Empty,
                FilePath = dto.FilePath ?? string.Empty,
                FileSize = dto.FileSize,
                FileType = dto.FileType ?? string.Empty,
                Version = "1.0",
                VersionDesc = dto.VersionDesc ?? string.Empty,
                Uploader = uploader ?? string.Empty,
                UploadTime = DateTime.Now,
                IsDelete = false
            };

            return await _documentRepository.AddAsync(document);
        }

        public async Task UpdateAsync(DocumentUpdateDTO dto)
        {
            var document = await _documentRepository.GetByIdAsync(dto.ID);
            if (document is null)
                throw new Exception("文档不存在");

            document.DocumentName = dto.DocumentName ?? document.DocumentName;
            document.DocumentType = dto.DocumentType ?? document.DocumentType;

            await _documentRepository.UpdateAsync(document);
        }

        public async Task DeleteAsync(int id) => await _documentRepository.DeleteAsync(id);

        public async Task<IEnumerable<DocumentVersionDTO?>> GetVersionsAsync(int documentId)
        {
            var versions = await _documentRepository.GetVersionsAsync(documentId);
            return versions.Select(v => v is null ? null : MapToVersionDTO(v));
        }

        private static string GenerateDocumentNo()
        {
            return $"DOC{DateTime.Now:yyyyMMdd}{DateTime.Now.Ticks.ToString().Substring(8)}";
        }

        private static DocumentResponseDTO MapToResponseDTO(Document document)
        {
            return new DocumentResponseDTO
            {
                ID = document.ID,
                DocumentNo = document.DocumentNo,
                DocumentName = document.DocumentName,
                ProjectId = document.ProjectId,
                ModuleId = document.ModuleId,
                DocumentType = document.DocumentType,
                FilePath = document.FilePath,
                FileSize = document.FileSize,
                FileType = document.FileType,
                Version = document.Version,
                VersionDesc = document.VersionDesc,
                Uploader = document.Uploader,
                UploadTime = document.UploadTime,
                Versions = []
            };
        }

        private static DocumentVersionDTO MapToVersionDTO(DocumentVersion version)
        {
            return new DocumentVersionDTO
            {
                ID = version.ID,
                DocumentId = version.DocumentId,
                Version = version.Version,
                FilePath = version.FilePath,
                VersionDesc = version.VersionDesc,
                Modifier = version.Modifier,
                ModifyTime = version.ModifyTime
            };
        }
    }
}