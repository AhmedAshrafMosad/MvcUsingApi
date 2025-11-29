using TaskManagementSystem.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagementSystem.Web.Services
{
    public interface ITaskApiService
    {
        Task<IEnumerable<TaskItem>> GetAllTasksAsync();
        Task<TaskItem> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskItem>> GetTasksByCompletionStatusAsync(bool isCompleted);
        Task<IEnumerable<TaskItem>> GetTasksSortedByDueDateAsync(bool ascending = true);
        Task<TaskItem> CreateTaskAsync(TaskItem taskItem);
        Task<TaskItem> UpdateTaskAsync(TaskItem taskItem);
        Task DeleteTaskAsync(int id);
    }
}