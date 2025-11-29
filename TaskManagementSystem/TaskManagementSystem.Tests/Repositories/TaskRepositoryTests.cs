using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Core.Entities;
using TaskManagementSystem.Infrastructure.Data;
using TaskManagementSystem.Infrastructure.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace TaskManagementSystem.Tests.Repositories
{
    public class TaskRepositoryTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly TaskRepository _repository;

        public TaskRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new TaskRepository(_context);
        }

        public void Dispose()
        {
            _context?.Dispose();
        }

        [Fact]
        public async Task AddAsync_ShouldAddTask()
        {
            // Arrange
            var task = new TaskItem
            {
                Title = "Test Task",
                Description = "Test Description",
                DueDate = DateTime.UtcNow.AddDays(1)
            };

            // Act
            var result = await _repository.AddAsync(task);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Title);
            Assert.True(result.Id > 0);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnTask()
        {
            // Arrange
            var task = new TaskItem
            {
                Title = "Test Task",
                Description = "Test Description",
                DueDate = DateTime.UtcNow.AddDays(1)
            };
            await _repository.AddAsync(task);

            // Act
            var result = await _repository.GetByIdAsync(task.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(task.Id, result.Id);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllTasks()
        {
            // Arrange
            await _repository.AddAsync(new TaskItem
            {
                Title = "Task 1",
                DueDate = DateTime.UtcNow.AddDays(1)
            });
            await _repository.AddAsync(new TaskItem
            {
                Title = "Task 2",
                DueDate = DateTime.UtcNow.AddDays(2)
            });

            // Act
            var result = await _repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByCompletionStatusAsync_ShouldReturnFilteredTasks()
        {
            // Arrange
            var completedTask = new TaskItem
            {
                Title = "Completed Task",
                DueDate = DateTime.UtcNow.AddDays(1),
                IsCompleted = true
            };
            var pendingTask = new TaskItem
            {
                Title = "Pending Task",
                DueDate = DateTime.UtcNow.AddDays(2),
                IsCompleted = false
            };

            await _repository.AddAsync(completedTask);
            await _repository.AddAsync(pendingTask);

            // Act
            var completedTasks = await _repository.GetByCompletionStatusAsync(true);
            var pendingTasks = await _repository.GetByCompletionStatusAsync(false);

            // Assert
            Assert.Single(completedTasks);
            Assert.Single(pendingTasks);
            Assert.Equal("Completed Task", completedTasks.First().Title);
            Assert.Equal("Pending Task", pendingTasks.First().Title);
        }

        [Fact]
        public async Task DeleteAsync_ShouldRemoveTask()
        {
            // Arrange
            var task = new TaskItem
            {
                Title = "Task to Delete",
                DueDate = DateTime.UtcNow.AddDays(1)
            };
            await _repository.AddAsync(task);

            // Act
            await _repository.DeleteAsync(task.Id);
            var result = await _repository.GetByIdAsync(task.Id);

            // Assert
            Assert.Null(result);
        }
    }
}