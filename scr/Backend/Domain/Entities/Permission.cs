using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_SYS_Permission")]
    public class Permission
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "RoleId", IsNullable = true)]
        public int? RoleId { get; set; }
        
        [SugarColumn(ColumnName = "ModuleId", IsNullable = true)]
        public int? ModuleId { get; set; }
        
        [SugarColumn(ColumnName = "PermissionName", IsNullable = false, Length = 50)]
        public string PermissionName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "PermissionCode", IsNullable = false, Length = 50)]
        public string PermissionCode { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "MenuPath", IsNullable = true, Length = 100)]
        public string? MenuPath { get; set; }
        
        [SugarColumn(ColumnName = "ParentId", IsNullable = true)]
        public int? ParentId { get; set; }
        
        [SugarColumn(ColumnName = "Sort", IsNullable = false)]
        public int Sort { get; set; }
        
        [SugarColumn(ColumnName = "IsMenu", IsNullable = false)]
        public bool IsMenu { get; set; }
        
        [SugarColumn(ColumnName = "IsDelete", IsNullable = false)]
        public bool IsDelete { get; set; }
    }
}
