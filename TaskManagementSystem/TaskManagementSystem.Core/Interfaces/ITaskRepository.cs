using TaskManagementSystem.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagementSystem.Core.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(int id);
        Task<IEnumerable<TaskItem>> GetAllAsync();
        Task<IEnumerable<TaskItem>> GetByCompletionStatusAsync(bool isCompleted);
        Task<IEnumerable<TaskItem>> GetSortedByDueDateAsync(bool ascending = true);
        Task<TaskItem> AddAsync(TaskItem taskItem);
        Task UpdateAsync(TaskItem taskItem);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}