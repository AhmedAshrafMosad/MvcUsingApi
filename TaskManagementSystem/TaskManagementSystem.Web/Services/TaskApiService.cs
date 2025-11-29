using Newtonsoft.Json;
using TaskManagementSystem.Core.Entities;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System;

namespace TaskManagementSystem.Web.Services
{
    public class TaskApiService : ITaskApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://localhost:7100/api/tasks";

        public TaskApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            // Set timeout to avoid long waits
            _httpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(_baseUrl);
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<TaskItem>>(content) ?? new List<TaskItem>();
            }
            catch (Exception ex)
            {
                // Log the error and return empty list
                Console.WriteLine($"API Error: {ex.Message}");
                return new List<TaskItem>();
            }
        }

        public async Task<TaskItem> GetTaskByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/{id}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<TaskItem>(content);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error: {ex.Message}");
                return null;
            }
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByCompletionStatusAsync(bool isCompleted)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/completed/{isCompleted}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<TaskItem>>(content) ?? new List<TaskItem>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error: {ex.Message}");
                return new List<TaskItem>();
            }
        }

        public async Task<IEnumerable<TaskItem>> GetTasksSortedByDueDateAsync(bool ascending = true)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/sorted?ascending={ascending}");
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IEnumerable<TaskItem>>(content) ?? new List<TaskItem>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error: {ex.Message}");
                return new List<TaskItem>();
            }
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem taskItem)
        {
            try
            {
                var json = JsonConvert.SerializeObject(taskItem);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_baseUrl, content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<TaskItem>(responseContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error: {ex.Message}");
                throw new ApplicationException("Failed to create task. Please ensure the API is running.");
            }
        }

        public async Task<TaskItem> UpdateTaskAsync(TaskItem taskItem)
        {
            try
            {
                var json = JsonConvert.SerializeObject(taskItem);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{_baseUrl}/{taskItem.Id}", content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<TaskItem>(responseContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error: {ex.Message}");
                throw new ApplicationException("Failed to update task. Please ensure the API is running.");
            }
        }

        public async Task DeleteTaskAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error: {ex.Message}");
                throw new ApplicationException("Failed to delete task. Please ensure the API is running.");
            }
        }
    }
}