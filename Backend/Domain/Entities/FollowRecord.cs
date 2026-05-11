using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_CRM_FollowRecord")]
    public class FollowRecord
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "CustomerId", IsNullable = false)]
        public int CustomerId { get; set; }
        
        [SugarColumn(ColumnName = "ContactId", IsNullable = true)]
        public int? ContactId { get; set; }
        
        [SugarColumn(ColumnName = "FollowType", IsNullable = false, Length = 20)]
        public string FollowType { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Content", IsNullable = false, Length = 500)]
        public string Content { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "NextFollowTime", IsNullable = true)]
        public DateTime? NextFollowTime { get; set; }
        
        [SugarColumn(ColumnName = "FollowTime", IsNullable = false)]
        public DateTime FollowTime { get; set; }
        
        [SugarColumn(ColumnName = "FollowUser", IsNullable = true, Length = 50)]
        public string? FollowUser { get; set; }
        
        [SugarColumn(ColumnName = "Creater", IsNullable = false, Length = 50)]
        public string Creater { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Modifier", IsNullable = true, Length = 50)]
        public string? Modifier { get; set; }
        
        [SugarColumn(ColumnName = "CreateTime", IsNullable = false)]
        public DateTime CreateTime { get; set; }
        
        [SugarColumn(ColumnName = "ModifyTime", IsNullable = true)]
        public DateTime? ModifyTime { get; set; }
        
        [SugarColumn(ColumnName = "IsDelete", IsNullable = false)]
        public bool IsDelete { get; set; }
    }
}
