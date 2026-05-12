using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public class DocumentCreateDTO
    {
        public string? DocumentName { get; set; }
        public int ProjectId { get; set; }
        public int ModuleId { get; set; }
        public string? DocumentType { get; set; }
        public string? FilePath { get; set; }
        public long FileSize { get; set; }
        public string? FileType { get; set; }
        public string? VersionDesc { get; set; }
    }

    public class DocumentUpdateDTO
    {
        public int ID { get; set; }
        public string? DocumentName { get; set; }
        public string? DocumentType { get; set; }
    }

    public class DocumentResponseDTO
    {
        public int ID { get; set; }
        public string? DocumentNo { get; set; }
        public string? DocumentName { get; set; }
        public int ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public int ModuleId { get; set; }
        public string? ModuleName { get; set; }
        public string? DocumentType { get; set; }
        public string? FilePath { get; set; }
        public long FileSize { get; set; }
        public string? FileType { get; set; }
        public string? Version { get; set; }
        public string? VersionDesc { get; set; }
        public string? Uploader { get; set; }
        public DateTime UploadTime { get; set; }
        
        public List<DocumentVersionDTO>? Versions { get; set; }
    }

    public class DocumentVersionDTO
    {
        public int ID { get; set; }
        public int DocumentId { get; set; }
        public string? Version { get; set; }
        public string? FilePath { get; set; }
        public string? VersionDesc { get; set; }
        public string? Modifier { get; set; }
        public DateTime ModifyTime { get; set; }
    }
}