using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public class CustomerCreateDTO
    {
        public string? CustomerName { get; set; }
        public string? Industry { get; set; }
        public string? CustomerLevel { get; set; }
        public string? Source { get; set; }
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
        public string? ProductionScale { get; set; }
        public string? MainProduct { get; set; }
        public string? BudgetRange { get; set; }
        public string? DecisionCycle { get; set; }
        public string? ResponsiblePerson { get; set; }
    }

    public class CustomerUpdateDTO
    {
        public int ID { get; set; }
        public string? CustomerName { get; set; }
        public string? Industry { get; set; }
        public string? CustomerLevel { get; set; }
        public string? Source { get; set; }
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
        public string? ProductionScale { get; set; }
        public string? MainProduct { get; set; }
        public string? BudgetRange { get; set; }
        public string? DecisionCycle { get; set; }
        public string? ResponsiblePerson { get; set; }
    }

    public class CustomerResponseDTO
    {
        public int ID { get; set; }
        public string? CustomerNo { get; set; }
        public string? CustomerName { get; set; }
        public string? Industry { get; set; }
        public string? CustomerLevel { get; set; }
        public string? Source { get; set; }
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
        public string? ProductionScale { get; set; }
        public string? MainProduct { get; set; }
        public string? BudgetRange { get; set; }
        public string? DecisionCycle { get; set; }
        public string? ResponsiblePerson { get; set; }
        public string? Status { get; set; }
        public string? Creater { get; set; }
        public DateTime CreateTime { get; set; }
        public string? Modifier { get; set; }
        public DateTime? ModifyTime { get; set; }
        
        public List<ContactResponseDTO>? Contacts { get; set; }
        public List<FollowRecordResponseDTO>? FollowRecords { get; set; }
    }
}