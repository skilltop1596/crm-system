using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IFollowRecordService
    {
        Task<FollowRecordResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<FollowRecordResponseDTO?>> GetAllAsync();
        Task<IEnumerable<FollowRecordResponseDTO?>> GetByCustomerIdAsync(int customerId);
        Task<int> CreateAsync(FollowRecordCreateDTO dto, string creater);
        Task UpdateAsync(FollowRecordUpdateDTO dto, string modifier);
    }

    public class FollowRecordService(IFollowRecordRepository followRecordRepository) : IFollowRecordService
    {
        private readonly IFollowRecordRepository _followRecordRepository = followRecordRepository;

        public async Task<FollowRecordResponseDTO?> GetByIdAsync(int id)
        {
            var record = await _followRecordRepository.GetByIdAsync(id);
            return record is null ? null : MapToResponseDTO(record);
        }

        public async Task<IEnumerable<FollowRecordResponseDTO?>> GetAllAsync()
        {
            var records = await _followRecordRepository.GetAllAsync();
            return records.Select(r => r is null ? null : MapToResponseDTO(r));
        }

        public async Task<IEnumerable<FollowRecordResponseDTO?>> GetByCustomerIdAsync(int customerId)
        {
            var records = await _followRecordRepository.GetByCustomerIdAsync(customerId);
            return records.Select(r => r is null ? null : MapToResponseDTO(r));
        }

        public async Task<int> CreateAsync(FollowRecordCreateDTO dto, string creater)
        {
            var record = new FollowRecord
            {
                CustomerId = dto.CustomerId,
                ContactId = dto.ContactId,
                FollowTime = dto.FollowTime,
                FollowType = dto.FollowType ?? string.Empty,
                Content = dto.Content ?? string.Empty,
                NextFollowTime = dto.NextFollowTime,
                FollowUser = dto.FollowUser ?? string.Empty,
                Creater = creater ?? string.Empty,
                CreateTime = DateTime.Now,
                IsDelete = false
            };

            return await _followRecordRepository.AddAsync(record);
        }

        public async Task UpdateAsync(FollowRecordUpdateDTO dto, string modifier)
        {
            var record = await _followRecordRepository.GetByIdAsync(dto.ID);
            if (record == null)
                throw new Exception("跟进记录不存在");

            record.FollowTime = dto.FollowTime;
            record.FollowType = dto.FollowType ?? record.FollowType;
            record.Content = dto.Content ?? record.Content;
            record.NextFollowTime = dto.NextFollowTime;
            record.Modifier = modifier ?? record.Modifier;
            record.ModifyTime = DateTime.Now;

            await _followRecordRepository.UpdateAsync(record);
        }

        private static FollowRecordResponseDTO MapToResponseDTO(FollowRecord record)
        {
            return new FollowRecordResponseDTO
            {
                ID = record.ID,
                CustomerId = record.CustomerId,
                ContactId = record.ContactId,
                FollowTime = record.FollowTime,
                FollowType = record.FollowType,
                Content = record.Content,
                NextFollowTime = record.NextFollowTime,
                FollowUser = record.FollowUser,
                CreateTime = record.CreateTime
            };
        }
    }
}