using TaskManager.Domain.Models;

namespace TaskManager.Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task<IEnumerable<Models.Task>> GetAllAsync(Guid userId,
            Domain.Models.Status? status = null, DateTime? dueDate = null, Domain.Models.Priority? priority = null, int? page = null, int? pageSize = null);

        Task<Models.Task> GetByIdAsync(Guid id, Guid userId);

        System.Threading.Tasks.Task AddAsync(Models.Task task);

        System.Threading.Tasks.Task DeleteAsync(Guid id, Guid userId);

        System.Threading.Tasks.Task UpdateAsync(Models.Task task);
    }
}
