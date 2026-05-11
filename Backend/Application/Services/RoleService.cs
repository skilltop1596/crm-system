using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IRoleService
    {
        Task<RoleResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<RoleResponseDTO?>> GetAllAsync();
        Task<int> CreateAsync(RoleCreateDTO dto, string creater);
        Task UpdateAsync(RoleUpdateDTO dto);
        Task DeleteAsync(int id);
    }

    public class RoleService(IRoleRepository roleRepository) : IRoleService
    {
        private readonly IRoleRepository _roleRepository = roleRepository;

        public async Task<RoleResponseDTO?> GetByIdAsync(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            return MapToResponseDTO(role);
        }

        public async Task<IEnumerable<RoleResponseDTO?>> GetAllAsync()
        {
            var roles = await _roleRepository.GetAllAsync();
            return roles.Select(MapToResponseDTO);
        }

        public async Task<int> CreateAsync(RoleCreateDTO dto, string creater)
        {
            var role = new Role
            {
                RoleName = dto.RoleName ?? string.Empty,
                RoleCode = dto.RoleCode ?? string.Empty,
                RoleDesc = dto.RoleDesc,
                Status = "Active",
                Creater = creater,
                CreateTime = DateTime.Now,
                IsDelete = false
            };

            return await _roleRepository.AddAsync(role);
        }

        public async Task UpdateAsync(RoleUpdateDTO dto)
        {
            var role = await _roleRepository.GetByIdAsync(dto.ID);
            ArgumentNullException.ThrowIfNull(role, nameof(role));

            role.RoleName = dto.RoleName ?? role.RoleName;
            role.RoleCode = dto.RoleCode ?? role.RoleCode;
            role.RoleDesc = dto.RoleDesc;
            role.Status = dto.Status ?? role.Status;

            await _roleRepository.UpdateAsync(role);
        }

        public async Task DeleteAsync(int id) => await _roleRepository.DeleteAsync(id);

        private static RoleResponseDTO? MapToResponseDTO(Role? role)
        {
            if (role is null) return null;
            
            return new RoleResponseDTO
            {
                ID = role.ID,
                RoleName = role.RoleName,
                RoleCode = role.RoleCode,
                RoleDesc = role.RoleDesc,
                Status = role.Status,
                CreateTime = role.CreateTime
            };
        }
    }
}