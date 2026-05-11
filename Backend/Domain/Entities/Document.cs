using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_DOC_Document")]
    public class Document
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "DocumentNo", IsNullable = false, Length = 50)]
        public string DocumentNo { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "DocumentName", IsNullable = false, Length = 100)]
        public string DocumentName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "ProjectId", IsNullable = false)]
        public int ProjectId { get; set; }
        
        [SugarColumn(ColumnName = "ModuleId", IsNullable = false)]
        public int ModuleId { get; set; }
        
        [SugarColumn(ColumnName = "DocumentType", IsNullable = false, Length = 20)]
        public string DocumentType { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "FilePath", IsNullable = false, Length = 300)]
        public string FilePath { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "FileSize", IsNullable = false)]
        public long FileSize { get; set; }
        
        [SugarColumn(ColumnName = "FileType", IsNullable = false, Length = 20)]
        public string FileType { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Version", IsNullable = false, Length = 10)]
        public string Version { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "VersionDesc", IsNullable = true, Length = 200)]
        public string? VersionDesc { get; set; }
        
        [SugarColumn(ColumnName = "Uploader", IsNullable = false, Length = 50)]
        public string Uploader { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "UploadTime", IsNullable = false)]
        public DateTime UploadTime { get; set; }
        
        [SugarColumn(ColumnName = "IsDelete", IsNullable = false)]
        public bool IsDelete { get; set; }
    }
}
