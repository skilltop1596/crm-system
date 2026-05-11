using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_CRM_Contact")]
    public class Contact
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "CustomerId", IsNullable = false)]
        public int CustomerId { get; set; }
        
        [SugarColumn(ColumnName = "ContactName", IsNullable = false, Length = 50)]
        public string ContactName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Phone", IsNullable = false, Length = 20)]
        public string Phone { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Position", IsNullable = true, Length = 50)]
        public string? Position { get; set; }
        
        [SugarColumn(ColumnName = "Email", IsNullable = true, Length = 100)]
        public string? Email { get; set; }
        
        [SugarColumn(ColumnName = "Remark", IsNullable = true, Length = 200)]
        public string? Remark { get; set; }
        
        [SugarColumn(ColumnName = "Modifier", IsNullable = true, Length = 50)]
        public string? Modifier { get; set; }
        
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
