using System;

namespace Application.DTOs
{
    public class ContactCreateDTO
    {
        public int CustomerId { get; set; }
        public string? ContactName { get; set; }
        public string? Position { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Remark { get; set; }
    }

    public class ContactUpdateDTO
    {
        public int ID { get; set; }
        public string? ContactName { get; set; }
        public string? Position { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Remark { get; set; }
    }

    public class ContactResponseDTO
    {
        public int ID { get; set; }
        public int CustomerId { get; set; }
        public string? ContactName { get; set; }
        public string? Position { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Remark { get; set; }
        public DateTime CreateTime { get; set; }
    }
}