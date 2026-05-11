using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IProjectService
    {
        Task<ProjectResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<ProjectResponseDTO?>> GetAllAsync();
        Task<IEnumerable<ProjectResponseDTO?>> GetByStatusAsync(string status);
        Task<int> CreateAsync(ProjectCreateDTO dto, string creater);
        Task UpdateAsync(ProjectUpdateDTO dto, string modifier);
        Task ArchiveAsync(int id);
        Task DeleteAsync(int id);
    }

    public class ProjectService(IProjectRepository projectRepository) : IProjectService
    {
        private readonly IProjectRepository _projectRepository = projectRepository;

        public async Task<ProjectResponseDTO?> GetByIdAsync(int id)
        {
            var project = await _projectRepository.GetByIdAsync(id);
            return project is null ? null : MapToResponseDTO(project);
        }

        public async Task<IEnumerable<ProjectResponseDTO?>> GetAllAsync()
        {
            var projects = await _projectRepository.GetAllAsync();
            return projects.Select(p => p is null ? null : MapToResponseDTO(p));
        }

        public async Task<IEnumerable<ProjectResponseDTO?>> GetByStatusAsync(string status)
        {
            var projects = await _projectRepository.GetByStatusAsync(status);
            return projects.Select(p => p is null ? null : MapToResponseDTO(p));
        }

        public async Task<int> CreateAsync(ProjectCreateDTO dto, string creater)
        {
            var project = new Project
            {
                ProjectNo = GenerateProjectNo(),
                ProjectName = dto.ProjectName ?? string.Empty,
                ProjectType = dto.ProjectType ?? string.Empty,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                ResponsiblePerson = dto.ResponsiblePerson ?? string.Empty,
                CustomerId = dto.CustomerId,
                ProjectDesc = dto.ProjectDesc ?? string.Empty,
                Status = "Planning",
                IsArchived = false,
                Creater = creater ?? string.Empty,
                CreateTime = DateTime.Now,
                IsDelete = false
            };

            return await _projectRepository.AddAsync(project);
        }

        public async Task UpdateAsync(ProjectUpdateDTO dto, string modifier)
        {
            var project = await _projectRepository.GetByIdAsync(dto.ID);
            if (project is null)
                throw new Exception("项目不存在");

            project.ProjectName = dto.ProjectName ?? project.ProjectName;
            project.ProjectType = dto.ProjectType ?? project.ProjectType;
            project.StartTime = dto.StartTime;
            project.EndTime = dto.EndTime;
            project.ResponsiblePerson = dto.ResponsiblePerson ?? project.ResponsiblePerson;
            project.CustomerId = dto.CustomerId;
            project.ProjectDesc = dto.ProjectDesc ?? project.ProjectDesc;
            project.Status = dto.Status ?? project.Status;
            project.Modifier = modifier ?? project.Modifier;
            project.ModifyTime = DateTime.Now;

            await _projectRepository.UpdateAsync(project);
        }

        public async Task ArchiveAsync(int id) => await _projectRepository.ArchiveAsync(id);

        public async Task DeleteAsync(int id) => await _projectRepository.DeleteAsync(id);

        private static string GenerateProjectNo()
        {
            return $"PRJ{DateTime.Now:yyyyMMdd}{DateTime.Now.Ticks.ToString().Substring(8)}";
        }

        private static ProjectResponseDTO MapToResponseDTO(Project project)
        {
            return new ProjectResponseDTO
            {
                ID = project.ID,
                ProjectNo = project.ProjectNo,
                ProjectName = project.ProjectName,
                ProjectType = project.ProjectType,
                StartTime = project.StartTime,
                EndTime = project.EndTime,
                ResponsiblePerson = project.ResponsiblePerson,
                CustomerId = project.CustomerId,
                ProjectDesc = project.ProjectDesc,
                Status = project.Status,
                IsArchived = project.IsArchived,
                CreateTime = project.CreateTime,
                Milestones = [],
                Feedbacks = []
            };
        }
    }
}