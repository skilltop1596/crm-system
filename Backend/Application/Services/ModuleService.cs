using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IModuleService
    {
        Task<ModuleResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<ModuleResponseDTO?>> GetAllAsync();
        Task<List<ModuleResponseDTO>> GetTreeAsync();
        Task<int> CreateAsync(ModuleCreateDTO dto, string creater);
        Task UpdateAsync(ModuleUpdateDTO dto, string modifier);
        Task DeleteAsync(int id);
    }

    public class ModuleService(IModuleRepository moduleRepository) : IModuleService
    {
        private readonly IModuleRepository _moduleRepository = moduleRepository;

        public async Task<ModuleResponseDTO?> GetByIdAsync(int id)
        {
            var module = await _moduleRepository.GetByIdAsync(id);
            return module is null ? null : MapToResponseDTO(module);
        }

        public async Task<IEnumerable<ModuleResponseDTO?>> GetAllAsync()
        {
            var modules = await _moduleRepository.GetAllAsync();
            return modules.Select(m => m is null ? null : MapToResponseDTO(m));
        }

        public async Task<List<ModuleResponseDTO>> GetTreeAsync()
        {
            var modules = await _moduleRepository.GetAllAsync();
            var moduleList = modules.Where(m => m is not null).Select(MapToResponseDTO).ToList();
            var rootModules = moduleList.Where(m => !m.ParentId.HasValue || m.ParentId.Value == 0).ToList();
            
            foreach (var module in rootModules)
            {
                if (module is null) continue;
                var moduleId = module.ID;
                var children = moduleList.Where(m => m is not null && m.ParentId.HasValue && m.ParentId.Value == moduleId).ToList();
                if (module.Children is not null)
                {
                    module.Children.AddRange(children);
                }
            }
            
            return rootModules;
        }

        public async Task<int> CreateAsync(ModuleCreateDTO dto, string creater)
        {
            var module = new Module
            {
                ModuleName = dto.ModuleName ?? string.Empty,
                ModuleCode = dto.ModuleCode ?? string.Empty,
                ParentId = dto.ParentId,
                ResponsiblePerson = dto.ResponsiblePerson ?? string.Empty,
                ModuleDesc = dto.ModuleDesc ?? string.Empty,
                Status = "Active",
                Sort = dto.Sort,
                Creater = creater ?? string.Empty,
                CreateTime = DateTime.Now,
                IsDelete = false
            };

            return await _moduleRepository.AddAsync(module);
        }

        public async Task UpdateAsync(ModuleUpdateDTO dto, string modifier)
        {
            var module = await _moduleRepository.GetByIdAsync(dto.ID);
            if (module is null)
                throw new Exception("模块不存在");

            module.ModuleName = dto.ModuleName ?? module.ModuleName;
            module.ModuleCode = dto.ModuleCode ?? module.ModuleCode;
            module.ParentId = dto.ParentId;
            module.ResponsiblePerson = dto.ResponsiblePerson ?? module.ResponsiblePerson;
            module.ModuleDesc = dto.ModuleDesc ?? module.ModuleDesc;
            module.Status = dto.Status ?? module.Status;
            module.Sort = dto.Sort;
            module.Modifier = modifier ?? module.Modifier;
            module.ModifyTime = DateTime.Now;

            await _moduleRepository.UpdateAsync(module);
        }

        public async Task DeleteAsync(int id) => await _moduleRepository.DeleteAsync(id);

        private static ModuleResponseDTO MapToResponseDTO(Module module)
        {
            return new ModuleResponseDTO
            {
                ID = module.ID,
                ModuleName = module.ModuleName,
                ModuleCode = module.ModuleCode,
                ParentId = module.ParentId,
                ResponsiblePerson = module.ResponsiblePerson,
                ModuleDesc = module.ModuleDesc,
                Status = module.Status,
                Sort = module.Sort,
                CreateTime = module.CreateTime,
                Children = new List<ModuleResponseDTO>()
            };
        }
    }
}