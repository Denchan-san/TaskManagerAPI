using TaskManager.Application.DTOs;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services
{
    public class TaskService
    {

        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<Domain.Models.Task> CreateAsync(TaskCreateDto dto, Guid userId)
        {
            var task = new Domain.Models.Task
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Status = dto.Status,
                Priority = dto.Priority,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                UserId = userId
            };

            await _taskRepository.AddAsync(task);
            return task;
        }

        public async Task<bool> DeleteAsync(Guid id, Guid userId)
        {
            var existing = await _taskRepository.GetByIdAsync(id, userId);
            if (existing == null) return false;

            await _taskRepository.DeleteAsync(id, userId);
            return true;
        }

        public async Task<IEnumerable<Domain.Models.Task>> GetAllAsync(Guid userId, Domain.Models.Status? status = null, DateTime? dueDate = null, Domain.Models.Priority? priority = null, int? page = null, int? pageSize = null)
        {
            return await _taskRepository.GetAllAsync(userId, status, dueDate, priority, page, pageSize);
        }

        public async Task<Domain.Models.Task?> GetByIdAsync(Guid id, Guid userId)
        {
            return await _taskRepository.GetByIdAsync(id, userId);
        }

        public async Task<bool> UpdateAsync(Guid taskId, TaskUpdateDto dto, Guid userId)
        {
            var existing = await _taskRepository.GetByIdAsync(taskId, userId);
            if (existing == null) return false;

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.DueDate = dto.DueDate;
            existing.Status = dto.Status;
            existing.Priority = dto.Priority;
            existing.UpdatedAt = DateTime.UtcNow;

            await _taskRepository.UpdateAsync(existing);
            return true;
        }
    }
}
