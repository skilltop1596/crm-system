using System;

namespace Application.DTOs
{
    public class UserCreateDTO
    {
        public string? UserName { get; set; }
        public string? RealName { get; set; }
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int RoleId { get; set; }
    }

    public class UserUpdateDTO
    {
        public int ID { get; set; }
        public string? RealName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int RoleId { get; set; }
        public string? Status { get; set; }
    }

    public class UserResponseDTO
    {
        public int ID { get; set; }
        public string? UserName { get; set; }
        public string? RealName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? Status { get; set; }
        public DateTime CreateTime { get; set; }
    }

    public class LoginDTO
    {
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }

    public class LoginResponseDTO
    {
        public int ID { get; set; }
        public string? UserName { get; set; }
        public string? RealName { get; set; }
        public string? Token { get; set; }
        public string? RoleName { get; set; }
    }
}