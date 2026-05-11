using System;
using SqlSugar;

namespace Domain.Entities
{
    [SugarTable("TB_CRM_Customer")]
    public class Customer
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID { get; set; }
        
        [SugarColumn(ColumnName = "CustomerNo", IsNullable = false, Length = 50)]
        public string CustomerNo { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "CustomerName", IsNullable = false, Length = 100)]
        public string CustomerName { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Industry", IsNullable = true, Length = 50)]
        public string? Industry { get; set; }
        
        [SugarColumn(ColumnName = "CustomerLevel", IsNullable = true, Length = 20)]
        public string? CustomerLevel { get; set; }
        
        [SugarColumn(ColumnName = "Source", IsNullable = true, Length = 50)]
        public string? Source { get; set; }
        
        [SugarColumn(ColumnName = "ContactPhone", IsNullable = false, Length = 20)]
        public string ContactPhone { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Address", IsNullable = true, Length = 200)]
        public string? Address { get; set; }
        
        [SugarColumn(ColumnName = "ProductionScale", IsNullable = true, Length = 100)]
        public string? ProductionScale { get; set; }
        
        [SugarColumn(ColumnName = "MainProduct", IsNullable = true, Length = 200)]
        public string? MainProduct { get; set; }
        
        [SugarColumn(ColumnName = "BudgetRange", IsNullable = true, Length = 50)]
        public string? BudgetRange { get; set; }
        
        [SugarColumn(ColumnName = "DecisionCycle", IsNullable = true, Length = 50)]
        public string? DecisionCycle { get; set; }
        
        [SugarColumn(ColumnName = "ResponsiblePerson", IsNullable = true, Length = 50)]
        public string? ResponsiblePerson { get; set; }
        
        [SugarColumn(ColumnName = "Status", IsNullable = false, Length = 20)]
        public string Status { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "Creater", IsNullable = false, Length = 50)]
        public string Creater { get; set; } = string.Empty;
        
        [SugarColumn(ColumnName = "CreateTime", IsNullable = false)]
        public DateTime CreateTime { get; set; }
        
        [SugarColumn(ColumnName = "Modifier", IsNullable = true, Length = 50)]
        public string? Modifier { get; set; }
        
        [SugarColumn(ColumnName = "ModifyTime", IsNullable = true)]
        public DateTime? ModifyTime { get; set; }
        
        [SugarColumn(ColumnName = "IsDelete", IsNullable = false)]
        public bool IsDelete { get; set; }
    }
}
