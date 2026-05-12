using System;
using System.Collections.Generic;

namespace Application.DTOs
{
    public class ModuleCreateDTO
    {
        public string? ModuleName { get; set; }
        public string? ModuleCode { get; set; }
        public int? ParentId { get; set; }
        public string? ResponsiblePerson { get; set; }
        public string? ModuleDesc { get; set; }
        public int Sort { get; set; }
    }

    public class ModuleUpdateDTO
    {
        public int ID { get; set; }
        public string? ModuleName { get; set; }
        public string? ModuleCode { get; set; }
        public int? ParentId { get; set; }
        public string? ResponsiblePerson { get; set; }
        public string? ModuleDesc { get; set; }
        public string? Status { get; set; }
        public int Sort { get; set; }
    }

    public class ModuleResponseDTO
    {
        public int ID { get; set; }
        public string? ModuleName { get; set; }
        public string? ModuleCode { get; set; }
        public int? ParentId { get; set; }
        public string? ParentName { get; set; }
        public string? ResponsiblePerson { get; set; }
        public string? ModuleDesc { get; set; }
        public string? Status { get; set; }
        public int Sort { get; set; }
        public DateTime CreateTime { get; set; }
        
        public List<ModuleResponseDTO>? Children { get; set; }
    }
}