using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Core.Entities;
using TaskManagementSystem.Web.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace TaskManagementSystem.Web.Controllers
{
    public class TasksController : Controller
    {
        private readonly ITaskApiService _taskApiService;

        public TasksController(ITaskApiService taskApiService)
        {
            _taskApiService = taskApiService;
        }

        // GET: Tasks
        public async Task<IActionResult> Index()
        {
            try
            {
                var tasks = await _taskApiService.GetAllTasksAsync();
                return View(tasks);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to load tasks: {ex.Message}";
                return View(new List<TaskItem>());
            }
        }

        // GET: Tasks/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var task = await _taskApiService.GetTaskByIdAsync(id);
                if (task == null)
                {
                    TempData["Error"] = "Task not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(task);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to load task details: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Tasks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaskItem taskItem)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await _taskApiService.CreateTaskAsync(taskItem);
                    TempData["Success"] = "Task created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                return View(taskItem);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to create task: {ex.Message}";
                return View(taskItem);
            }
        }

        // GET: Tasks/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var task = await _taskApiService.GetTaskByIdAsync(id);
                if (task == null)
                {
                    TempData["Error"] = "Task not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(task);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to load task for editing: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Tasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TaskItem taskItem)
        {
            try
            {
                if (id != taskItem.Id)
                {
                    TempData["Error"] = "Task ID mismatch.";
                    return RedirectToAction(nameof(Index));
                }

                if (ModelState.IsValid)
                {
                    await _taskApiService.UpdateTaskAsync(taskItem);
                    TempData["Success"] = "Task updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                return View(taskItem);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to update task: {ex.Message}";
                return View(taskItem);
            }
        }

        // GET: Tasks/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var task = await _taskApiService.GetTaskByIdAsync(id);
                if (task == null)
                {
                    TempData["Error"] = "Task not found.";
                    return RedirectToAction(nameof(Index));
                }
                return View(task);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to load task for deletion: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Tasks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _taskApiService.DeleteTaskAsync(id);
                TempData["Success"] = "Task deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to delete task: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Tasks/Filter
        public async Task<IActionResult> Filter(bool isCompleted)
        {
            try
            {
                var tasks = await _taskApiService.GetTasksByCompletionStatusAsync(isCompleted);
                ViewBag.FilterStatus = isCompleted ? "Completed" : "Pending";
                return View("Index", tasks);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to filter tasks: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Tasks/Sort
        public async Task<IActionResult> Sort(bool ascending = true)
        {
            try
            {
                var tasks = await _taskApiService.GetTasksSortedByDueDateAsync(ascending);
                ViewBag.SortOrder = ascending ? "Ascending" : "Descending";
                return View("Index", tasks);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to sort tasks: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}   