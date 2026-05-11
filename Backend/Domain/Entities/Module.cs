using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_MODULE_Module")]
    public class Module
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "ModuleName", IsNullable = false, Length = 50)]
        public string ModuleName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "ModuleCode", IsNullable = false, Length = 50)]
        public string ModuleCode { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "ParentId", IsNullable = true)]
        public int? ParentId { get; set; }
        
        [SugarColumn(ColumnName = "ResponsiblePerson", IsNullable = false, Length = 50)]
        public string ResponsiblePerson { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "ModuleDesc", IsNullable = true, Length = 200)]
        public string? ModuleDesc { get; set; }
        
        [SugarColumn(ColumnName = "Status", IsNullable = false, Length = 20)]
        public string Status { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Modifier", IsNullable = true, Length = 50)]
        public string? Modifier { get; set; }
        
        [SugarColumn(ColumnName = "Sort", IsNullable = false)]
        public int Sort { get; set; }
        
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
