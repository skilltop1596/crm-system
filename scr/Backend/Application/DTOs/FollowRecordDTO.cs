using System;

namespace Application.DTOs
{
    public class FollowRecordCreateDTO
    {
        public int CustomerId { get; set; }
        public int? ContactId { get; set; }
        public DateTime FollowTime { get; set; }
        public string? FollowType { get; set; }
        public string? Content { get; set; }
        public DateTime? NextFollowTime { get; set; }
        public string? FollowUser { get; set; }
    }

    public class FollowRecordUpdateDTO
    {
        public int ID { get; set; }
        public DateTime FollowTime { get; set; }
        public string? FollowType { get; set; }
        public string? Content { get; set; }
        public DateTime? NextFollowTime { get; set; }
    }

    public class FollowRecordResponseDTO
    {
        public int ID { get; set; }
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public int? ContactId { get; set; }
        public string? ContactName { get; set; }
        public DateTime FollowTime { get; set; }
        public string? FollowType { get; set; }
        public string? Content { get; set; }
        public DateTime? NextFollowTime { get; set; }
        public string? FollowUser { get; set; }
        public DateTime CreateTime { get; set; }
    }
}