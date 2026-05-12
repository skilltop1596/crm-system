using System.Collections.Generic;

namespace Application.DTOs
{
    public class PermissionCreateDTO
    {
        public string? PermissionName { get; set; }
        public string? PermissionCode { get; set; }
        public string? MenuPath { get; set; }
        public int? ParentId { get; set; }
        public int Sort { get; set; }
        public bool IsMenu { get; set; }
    }

    public class PermissionUpdateDTO
    {
        public int ID { get; set; }
        public string? PermissionName { get; set; }
        public string? PermissionCode { get; set; }
        public string? MenuPath { get; set; }
        public int? ParentId { get; set; }
        public int Sort { get; set; }
        public bool IsMenu { get; set; }
    }

    public class PermissionResponseDTO
    {
        public int ID { get; set; }
        public string? PermissionName { get; set; }
        public string? PermissionCode { get; set; }
        public string? MenuPath { get; set; }
        public int? ParentId { get; set; }
        public int Sort { get; set; }
        public bool IsMenu { get; set; }
        
        public List<PermissionResponseDTO?>? Children { get; set; }
    }
}