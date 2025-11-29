using TaskManagementSystem.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagementSystem.Core.Interfaces
{
    public interface ITaskService
    {
        Task<TaskItem?> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskItem>> GetAllTasksAsync();
        Task<IEnumerable<TaskItem>> GetTasksByCompletionStatusAsync(bool isCompleted);
        Task<IEnumerable<TaskItem>> GetTasksSortedByDueDateAsync(bool ascending = true);
        Task<TaskItem> CreateTaskAsync(TaskItem taskItem);
        Task<TaskItem> UpdateTaskAsync(int id, TaskItem taskItem);
        Task DeleteTaskAsync(int id);
    }
}