using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_DOC_DocumentVersion")]
    public class DocumentVersion
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "DocumentId", IsNullable = false)]
        public int DocumentId { get; set; }
        
        [SugarColumn(ColumnName = "Version", IsNullable = false, Length = 10)]
        public string Version { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "FilePath", IsNullable = false, Length = 300)]
        public string FilePath { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "VersionDesc", IsNullable = true, Length = 200)]
        public string? VersionDesc { get; set; }
        
        [SugarColumn(ColumnName = "Modifier", IsNullable = false, Length = 50)]
        public string Modifier { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "ModifyTime", IsNullable = false)]
        public DateTime ModifyTime { get; set; }
        
        [SugarColumn(ColumnName = "IsDelete", IsNullable = false)]
        public bool IsDelete { get; set; }
    }
}
