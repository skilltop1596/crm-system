using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_SYS_User")]
    public class User
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "UserName", IsNullable = false, Length = 50)]
        public string UserName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "RealName", IsNullable = false, Length = 50)]
        public string RealName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Password", IsNullable = false, Length = 100)]
        public string Password { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Email", IsNullable = true, Length = 100)]
        public string? Email { get; set; }
        
        [SugarColumn(ColumnName = "Phone", IsNullable = true, Length = 20)]
        public string? Phone { get; set; }
        
        [SugarColumn(ColumnName = "RoleId", IsNullable = true)]
        public int? RoleId { get; set; }
        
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