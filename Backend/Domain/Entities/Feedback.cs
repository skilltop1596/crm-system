using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_WORKORDER_Feedback")]
    public class Feedback
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "FeedbackNo", IsNullable = false, Length = 50)]
        public string FeedbackNo { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "FeedbackType", IsNullable = false, Length = 20)]
        public string FeedbackType { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Priority", IsNullable = false, Length = 10)]
        public string Priority { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "ProjectId", IsNullable = false)]
        public int ProjectId { get; set; }
        
        [SugarColumn(ColumnName = "ModuleId", IsNullable = false)]
        public int ModuleId { get; set; }
        
        [SugarColumn(ColumnName = "CustomerId", IsNullable = true)]
        public int? CustomerId { get; set; }
        
        [SugarColumn(ColumnName = "ContactId", IsNullable = true)]
        public int? ContactId { get; set; }
        
        [SugarColumn(ColumnName = "FeedbackContent", IsNullable = false, Length = 500)]
        public string FeedbackContent { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "EmergencyReason", IsNullable = true, Length = 200)]
        public string? EmergencyReason { get; set; }
        
        [SugarColumn(ColumnName = "Handler", IsNullable = true, Length = 50)]
        public string? Handler { get; set; }
        
        [SugarColumn(ColumnName = "HandleRemark", IsNullable = true, Length = 300)]
        public string? HandleRemark { get; set; }
        
        [SugarColumn(ColumnName = "Status", IsNullable = false, Length = 20)]
        public string Status { get; set; } = string.Empty;
        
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
