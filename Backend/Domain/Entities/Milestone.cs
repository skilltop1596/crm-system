using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_PROJECT_Milestone")]
    public class Milestone
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "ProjectId", IsNullable = false)]
        public int ProjectId { get; set; }
        
        [SugarColumn(ColumnName = "MilestoneName", IsNullable = false, Length = 50)]
        public string MilestoneName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "PlanTime", IsNullable = false)]
        public DateTime PlanTime { get; set; }
        
        [SugarColumn(ColumnName = "ActualTime", IsNullable = true)]
        public DateTime? ActualTime { get; set; }
        
        [SugarColumn(ColumnName = "ResponsiblePerson", IsNullable = false, Length = 50)]
        public string ResponsiblePerson { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Remark", IsNullable = true, Length = 300)]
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
