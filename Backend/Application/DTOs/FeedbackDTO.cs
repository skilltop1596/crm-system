using System;

namespace Application.DTOs
{
    public class FeedbackCreateDTO
    {
        public string? FeedbackType { get; set; }
        public string? Priority { get; set; }
        public int ProjectId { get; set; }
        public int ModuleId { get; set; }
        public int? CustomerId { get; set; }
        public int? ContactId { get; set; }
        public string? FeedbackContent { get; set; }
        public string? EmergencyReason { get; set; }
    }

    public class FeedbackUpdateDTO
    {
        public int ID { get; set; }
        public string? Status { get; set; }
        public string? Handler { get; set; }
        public string? HandleRemark { get; set; }
    }

    public class FeedbackResponseDTO
    {
        public int ID { get; set; }
        public string? FeedbackNo { get; set; }
        public string? FeedbackType { get; set; }
        public string? Priority { get; set; }
        public int ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public int ModuleId { get; set; }
        public string? ModuleName { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? FeedbackContent { get; set; }
        public string? EmergencyReason { get; set; }
        public string? Status { get; set; }
        public string? Handler { get; set; }
        public string? HandleRemark { get; set; }
        public DateTime CreateTime { get; set; }
    }
}