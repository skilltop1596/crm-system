using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IFeedbackService
    {
        Task<FeedbackResponseDTO?> GetByIdAsync(int id);
        Task<IEnumerable<FeedbackResponseDTO?>> GetAllAsync();
        Task<IEnumerable<FeedbackResponseDTO?>> GetByProjectIdAsync(int projectId);
        Task<int> CreateAsync(FeedbackCreateDTO dto, string creater);
        Task UpdateAsync(FeedbackUpdateDTO dto, string modifier);
        Task DeleteAsync(int id);
    }

    public class FeedbackService(IFeedbackRepository feedbackRepository) : IFeedbackService
    {
        private readonly IFeedbackRepository _feedbackRepository = feedbackRepository;

        public async Task<FeedbackResponseDTO?> GetByIdAsync(int id)
        {
            var feedback = await _feedbackRepository.GetByIdAsync(id);
            return feedback is null ? null : MapToResponseDTO(feedback);
        }

        public async Task<IEnumerable<FeedbackResponseDTO?>> GetAllAsync()
        {
            var feedbacks = await _feedbackRepository.GetAllAsync();
            return feedbacks.Select(f => f is null ? null : MapToResponseDTO(f));
        }

        public async Task<IEnumerable<FeedbackResponseDTO?>> GetByProjectIdAsync(int projectId)
        {
            var feedbacks = await _feedbackRepository.GetByProjectIdAsync(projectId);
            return feedbacks.Select(f => f is null ? null : MapToResponseDTO(f));
        }

        public async Task<int> CreateAsync(FeedbackCreateDTO dto, string creater)
        {
            var feedback = new Feedback
            {
                FeedbackNo = GenerateFeedbackNo(),
                FeedbackType = dto.FeedbackType ?? string.Empty,
                Priority = dto.Priority ?? string.Empty,
                ProjectId = dto.ProjectId,
                ModuleId = dto.ModuleId,
                CustomerId = dto.CustomerId,
                ContactId = dto.ContactId,
                FeedbackContent = dto.FeedbackContent ?? string.Empty,
                EmergencyReason = dto.EmergencyReason ?? string.Empty,
                Status = "Submitted",
                Creater = creater ?? string.Empty,
                CreateTime = DateTime.Now,
                IsDelete = false
            };

            return await _feedbackRepository.AddAsync(feedback);
        }

        public async Task UpdateAsync(FeedbackUpdateDTO dto, string modifier)
        {
            var feedback = await _feedbackRepository.GetByIdAsync(dto.ID);
            if (feedback is null)
                throw new Exception("反馈不存在");

            feedback.Status = dto.Status ?? feedback.Status;
            feedback.Handler = dto.Handler ?? feedback.Handler;
            feedback.HandleRemark = dto.HandleRemark ?? feedback.HandleRemark;
            feedback.Modifier = modifier ?? feedback.Modifier;
            feedback.ModifyTime = DateTime.Now;

            await _feedbackRepository.UpdateAsync(feedback);
        }

        public async Task DeleteAsync(int id) => await _feedbackRepository.DeleteAsync(id);

        private static string GenerateFeedbackNo()
        {
            return $"FB{DateTime.Now:yyyyMMdd}{DateTime.Now.Ticks.ToString().Substring(8)}";
        }

        private static FeedbackResponseDTO MapToResponseDTO(Feedback feedback)
        {
            return new FeedbackResponseDTO
            {
                ID = feedback.ID,
                FeedbackNo = feedback.FeedbackNo,
                FeedbackType = feedback.FeedbackType,
                Priority = feedback.Priority,
                ProjectId = feedback.ProjectId,
                ModuleId = feedback.ModuleId,
                CustomerId = feedback.CustomerId,
                FeedbackContent = feedback.FeedbackContent,
                EmergencyReason = feedback.EmergencyReason,
                Status = feedback.Status,
                Handler = feedback.Handler,
                HandleRemark = feedback.HandleRemark,
                CreateTime = feedback.CreateTime
            };
        }
    }
}