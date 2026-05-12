using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_PRJ_Project")]
    public class Project
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "ProjectNo", IsNullable = false, Length = 50)]
        public string ProjectNo { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "ProjectName", IsNullable = false, Length = 100)]
        public string ProjectName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "ProjectType", IsNullable = false, Length = 20)]
        public string ProjectType { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "StartTime", IsNullable = false)]
        public DateTime StartTime { get; set; }
        
        [SugarColumn(ColumnName = "EndTime", IsNullable = false)]
        public DateTime EndTime { get; set; }
        
        [SugarColumn(ColumnName = "ResponsiblePerson", IsNullable = false, Length = 50)]
        public string ResponsiblePerson { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "CustomerId", IsNullable = true)]
        public int? CustomerId { get; set; }
        
        [SugarColumn(ColumnName = "ProjectDesc", IsNullable = true, Length = 500)]
        public string? ProjectDesc { get; set; }
        
        [SugarColumn(ColumnName = "Status", IsNullable = false, Length = 20)]
        public string Status { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Modifier", IsNullable = true, Length = 50)]
        public string? Modifier { get; set; }
        
        [SugarColumn(ColumnName = "IsArchived", IsNullable = false)]
        public bool IsArchived { get; set; }
        
        [SugarColumn(ColumnName = "ArchiveTime", IsNullable = true)]
        public DateTime? ArchiveTime { get; set; }
        
        [SugarColumn(ColumnName = "Creater", IsNullable = false, Length = 50)]
        public string Creater { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "CreateTime", IsNullable = false)]
        public DateTime CreateTime { get; set; }
        
        [SugarColumn(ColumnName = "ModifyTime", IsNullable = true)]
        public DateTime? ModifyTime { get; set; }
        
        [SugarColumn(ColumnName = "IsDelete", IsNullable = false)]
        public bool IsDelete { get; set; }
    }
}
