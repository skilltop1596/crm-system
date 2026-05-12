using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public class ProjectCreateDTO
    {
        public string? ProjectName { get; set; }
        public string? ProjectType { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? ResponsiblePerson { get; set; }
        public int? CustomerId { get; set; }
        public string? ProjectDesc { get; set; }
    }

    public class ProjectUpdateDTO
    {
        public int ID { get; set; }
        public string? ProjectName { get; set; }
        public string? ProjectType { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? ResponsiblePerson { get; set; }
        public int? CustomerId { get; set; }
        public string? ProjectDesc { get; set; }
        public string? Status { get; set; }
    }

    public class ProjectResponseDTO
    {
        public int ID { get; set; }
        public string? ProjectNo { get; set; }
        public string? ProjectName { get; set; }
        public string? ProjectType { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? ResponsiblePerson { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? ProjectDesc { get; set; }
        public string? Status { get; set; }
        public bool IsArchived { get; set; }
        public DateTime CreateTime { get; set; }
        
        public List<MilestoneResponseDTO>? Milestones { get; set; }
        public List<FeedbackResponseDTO>? Feedbacks { get; set; }
    }

    public class MilestoneCreateDTO
    {
        public int ProjectId { get; set; }
        public string? MilestoneName { get; set; }
        public DateTime PlanTime { get; set; }
        public string? ResponsiblePerson { get; set; }
        public string? Remark { get; set; }
    }

    public class MilestoneUpdateDTO
    {
        public int ID { get; set; }
        public DateTime? ActualTime { get; set; }
        public string? Status { get; set; }
        public string? Remark { get; set; }
    }

    public class MilestoneResponseDTO
    {
        public int ID { get; set; }
        public int ProjectId { get; set; }
        public string? MilestoneName { get; set; }
        public DateTime PlanTime { get; set; }
        public DateTime? ActualTime { get; set; }
        public string? ResponsiblePerson { get; set; }
        public string? Remark { get; set; }
        public string? Status { get; set; }
        public DateTime CreateTime { get; set; }
    }
}