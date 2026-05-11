using System;

namespace Application.DTOs
{
    public class RoleCreateDTO
    {
        public string? RoleName { get; set; }
        public string? RoleCode { get; set; }
        public string? RoleDesc { get; set; }
    }

    public class RoleUpdateDTO
    {
        public int ID { get; set; }
        public string? RoleName { get; set; }
        public string? RoleCode { get; set; }
        public string? RoleDesc { get; set; }
        public string? Status { get; set; }
    }

    public class RoleResponseDTO
    {
        public int ID { get; set; }
        public string? RoleName { get; set; }
        public string? RoleCode { get; set; }
        public string? RoleDesc { get; set; }
        public string? Status { get; set; }
        public DateTime CreateTime { get; set; }
    }
}