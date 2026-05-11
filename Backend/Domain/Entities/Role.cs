using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_SYS_Role")]
    public class Role
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "RoleName", IsNullable = false, Length = 50)]
        public string RoleName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "RoleCode", IsNullable = false, Length = 50)]
        public string RoleCode { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "RoleDesc", IsNullable = true, Length = 200)]
        public string? RoleDesc { get; set; }
        
        [SugarColumn(ColumnName = "Status", IsNullable = false, Length = 20)]
        public string Status { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Creater", IsNullable = false, Length = 50)]
        public string Creater { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "CreateTime", IsNullable = false)]
        public DateTime CreateTime { get; set; }
        
        [SugarColumn(ColumnName = "IsDelete", IsNullable = false)]
        public bool IsDelete { get; set; }
    }
}
