using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IPermissionService
    {
        Task<PermissionResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<PermissionResponseDTO?>> GetAllAsync();
        Task<List<PermissionResponseDTO>> GetTreeAsync();
        Task<int> CreateAsync(PermissionCreateDTO dto);
        Task UpdateAsync(PermissionUpdateDTO dto);
        Task DeleteAsync(int id);
    }

    public class PermissionService(IPermissionRepository permissionRepository) : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository = permissionRepository;

        public async Task<PermissionResponseDTO?> GetByIdAsync(int id)
        {
            var permission = await _permissionRepository.GetByIdAsync(id);
            return permission is null ? null : MapToResponseDTO(permission);
        }

        public async Task<IEnumerable<PermissionResponseDTO?>> GetAllAsync()
        {
            var permissions = await _permissionRepository.GetAllAsync();
            return permissions.Select(p => p is null ? null : MapToResponseDTO(p));
        }

        public async Task<List<PermissionResponseDTO>> GetTreeAsync()
        {
            var permissions = await _permissionRepository.GetAllAsync();
            var permissionList = permissions.Where(p => p is not null).Select(MapToResponseDTO).ToList();
            var rootPermissions = permissionList.Where(p => !p.ParentId.HasValue || p.ParentId.Value == 0).ToList();
            
            foreach (var permission in rootPermissions)
            {
                if (permission is null) continue;
                var permissionId = permission.ID;
                var children = permissionList.Where(p => p is not null && p.ParentId.HasValue && p.ParentId.Value == permissionId).ToList();
                if (permission.Children is not null)
                {
                    permission.Children.AddRange(children);
                }
            }
            
            return rootPermissions;
        }

        public async Task<int> CreateAsync(PermissionCreateDTO dto)
        {
            var permission = new Permission
            {
                PermissionName = dto.PermissionName ?? string.Empty,
                PermissionCode = dto.PermissionCode ?? string.Empty,
                MenuPath = dto.MenuPath,
                ParentId = dto.ParentId,
                Sort = dto.Sort,
                IsMenu = dto.IsMenu,
                IsDelete = false
            };

            return await _permissionRepository.AddAsync(permission);
        }

        public async Task UpdateAsync(PermissionUpdateDTO dto)
        {
            var permission = await _permissionRepository.GetByIdAsync(dto.ID);
            if (permission is null)
                throw new Exception("权限不存在");

            permission.PermissionName = dto.PermissionName ?? permission.PermissionName;
            permission.PermissionCode = dto.PermissionCode ?? permission.PermissionCode;
            permission.MenuPath = dto.MenuPath;
            permission.ParentId = dto.ParentId;
            permission.Sort = dto.Sort;
            permission.IsMenu = dto.IsMenu;

            await _permissionRepository.UpdateAsync(permission);
        }

        public async Task DeleteAsync(int id) => await _permissionRepository.DeleteAsync(id);

        private static PermissionResponseDTO MapToResponseDTO(Permission permission)
        {
            return new PermissionResponseDTO
            {
                ID = permission.ID,
                PermissionName = permission.PermissionName,
                PermissionCode = permission.PermissionCode,
                MenuPath = permission.MenuPath,
                ParentId = permission.ParentId,
                Sort = permission.Sort,
                IsMenu = permission.IsMenu,
                Children = new List<PermissionResponseDTO?>()
            };
        }
    }
}