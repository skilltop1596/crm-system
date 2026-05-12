using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IUserService
    {
        Task<UserResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<UserResponseDTO>> GetAllAsync();
        Task<int> CreateAsync(UserCreateDTO dto, string creater);
        Task UpdateAsync(UserUpdateDTO dto);
        Task DeleteAsync(int id);
        Task<LoginResponseDTO> LoginAsync(LoginDTO dto);
    }

    public class UserService(IUserRepository userRepository, IRoleRepository roleRepository, IConfiguration configuration) : IUserService
    {
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IRoleRepository _roleRepository = roleRepository;
        private readonly IConfiguration _configuration = configuration;

        public async Task<UserResponseDTO?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return await MapToResponseDTO(user);
        }

        public async Task<IEnumerable<UserResponseDTO>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            var roles = (await _roleRepository.GetAllAsync()).ToDictionary(r => r.ID, r => r.RoleName);
            
            return users.Select(u =>
            {
                roles.TryGetValue(u.RoleId ?? 0, out var roleName);
                return new UserResponseDTO
                {
                    ID = u.ID,
                    UserName = u.UserName,
                    RealName = u.RealName,
                    Email = u.Email,
                    Phone = u.Phone,
                    RoleId = u.RoleId ?? 0,
                    RoleName = roleName ?? "",
                    Status = u.Status,
                    CreateTime = u.CreateTime
                };
            });
        }

        public async Task<int> CreateAsync(UserCreateDTO dto, string creater)
        {
            var user = new User
            {
                UserName = dto.UserName ?? string.Empty,
                RealName = dto.RealName ?? string.Empty,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password ?? string.Empty),
                Email = dto.Email,
                Phone = dto.Phone,
                RoleId = dto.RoleId,
                Status = "Active",
                Creater = creater,
                CreateTime = DateTime.Now,
                IsDelete = false
            };

            return await _userRepository.AddAsync(user);
        }

        public async Task UpdateAsync(UserUpdateDTO dto)
        {
            var user = await _userRepository.GetByIdAsync(dto.ID);
            ArgumentNullException.ThrowIfNull(user, nameof(user));

            user.RealName = dto.RealName ?? user.RealName;
            user.Email = dto.Email;
            user.Phone = dto.Phone;
            user.RoleId = dto.RoleId;
            user.Status = dto.Status ?? user.Status;

            await _userRepository.UpdateAsync(user);
        }

        public async Task DeleteAsync(int id) => await _userRepository.DeleteAsync(id);

        public async Task<LoginResponseDTO> LoginAsync(LoginDTO dto)
        {
            var user = await _userRepository.GetByUserNameAsync(dto.UserName ?? string.Empty);
            if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password ?? string.Empty, user.Password))
                throw new Exception("用户名或密码错误");

            if (user.Status != "Active")
                throw new Exception("用户已禁用");

            var role = await _roleRepository.GetByIdAsync(user.RoleId ?? 0);
            var token = GenerateToken(user, role);

            return new LoginResponseDTO
            {
                ID = user.ID,
                UserName = user.UserName,
                RealName = user.RealName,
                Token = token,
                RoleName = role?.RoleName ?? ""
            };
        }

        private string GenerateToken(User user, Role? role)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.NameIdentifier, user.ID.ToString()),
                new(ClaimTypes.Role, role?.RoleName ?? "")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "DefaultSecretKey12345"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<UserResponseDTO?> MapToResponseDTO(User? user)
        {
            if (user is null) return null;
            
            var role = await _roleRepository.GetByIdAsync(user.RoleId ?? 0);
            return new UserResponseDTO
            {
                ID = user.ID,
                UserName = user.UserName,
                RealName = user.RealName,
                Email = user.Email,
                Phone = user.Phone,
                RoleId = user.RoleId ?? 0,
                RoleName = role?.RoleName ?? "",
                Status = user.Status,
                CreateTime = user.CreateTime
            };
        }
    }
}