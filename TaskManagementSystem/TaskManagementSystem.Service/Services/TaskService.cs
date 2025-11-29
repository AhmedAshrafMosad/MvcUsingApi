using TaskManagementSystem.Core.Entities;
using TaskManagementSystem.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagementSystem.Service.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _taskRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        {
            return await _taskRepository.GetAllAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByCompletionStatusAsync(bool isCompleted)
        {
            return await _taskRepository.GetByCompletionStatusAsync(isCompleted);
        }

        public async Task<IEnumerable<TaskItem>> GetTasksSortedByDueDateAsync(bool ascending = true)
        {
            return await _taskRepository.GetSortedByDueDateAsync(ascending);
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem taskItem)
        {
            // Validation: DueDate must be in the future
            if (taskItem.DueDate <= DateTime.UtcNow)
            {
                throw new ArgumentException("Due date must be in the future.");
            }

            // Validation: Title is required
            if (string.IsNullOrWhiteSpace(taskItem.Title))
            {
                throw new ArgumentException("Title is required.");
            }

            taskItem.CreatedAt = DateTime.UtcNow;
            return await _taskRepository.AddAsync(taskItem);
        }

        public async Task<TaskItem> UpdateTaskAsync(int id, TaskItem taskItem)
        {
            var existingTask = await _taskRepository.GetByIdAsync(id);
            if (existingTask == null)
            {
                throw new KeyNotFoundException($"Task with ID {id} not found.");
            }

            // Validation: DueDate must be in the future
            if (taskItem.DueDate <= DateTime.UtcNow)
            {
                throw new ArgumentException("Due date must be in the future.");
            }

            // Validation: Title is required
            if (string.IsNullOrWhiteSpace(taskItem.Title))
            {
                throw new ArgumentException("Title is required.");
            }

            existingTask.Title = taskItem.Title;
            existingTask.Description = taskItem.Description;
            existingTask.DueDate = taskItem.DueDate;
            existingTask.IsCompleted = taskItem.IsCompleted;
            existingTask.UpdatedAt = DateTime.UtcNow;

            await _taskRepository.UpdateAsync(existingTask);
            return existingTask;
        }

        public async Task DeleteTaskAsync(int id)
        {
            if (!await _taskRepository.ExistsAsync(id))
            {
                throw new KeyNotFoundException($"Task with ID {id} not found.");
            }

            await _taskRepository.DeleteAsync(id);
        }
    }
}