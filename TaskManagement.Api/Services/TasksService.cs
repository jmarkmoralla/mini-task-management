using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Helpers;
using TaskManagement.Data.Context;
using TaskManagement.Data.DTOs;
using TaskManagement.Data.Entities;

namespace TaskManagement.Api.Services
{
    public class TasksService : ITasksService
    {
        private readonly AppDbContext _context;

        public TasksService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TasksDto>> GetAllTasksAsync()
        {
            var tasks = await _context.Tasks
                .Include(t => t.TaskItems)
                .ThenInclude(ti => ti.Employee)
                .ToListAsync();

            return tasks.Select(MapToDto).ToList();
        }

        public async Task<TasksDto> GetTaskByIdAsync(int taskId)
        {
            var task = await _context.Tasks
                .Include(t => t.TaskItems)
                .ThenInclude(ti => ti.Employee)
                .FirstOrDefaultAsync(t => t.TaskId == taskId);

            if (task == null)
                throw new KeyNotFoundException($"Task with ID {taskId} not found.");

            return MapToDto(task);
        }

        public async Task<TasksDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            var task = new Tasks
            {
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return MapToDto(task);
        }

        public async Task<TasksDto> UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto)
        {
            var task = await _context.Tasks.FindAsync(taskId);

            if (task == null)
                throw new KeyNotFoundException($"Task with ID {taskId} not found.");

            task.Title = updateTaskDto.Title;
            task.Description = updateTaskDto.Description;
            task.UpdatedAt = DateTime.UtcNow;

            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();

            return await GetTaskByIdAsync(taskId);
        }

        public async Task<bool> DeleteTaskAsync(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);

            if (task == null)
                throw new KeyNotFoundException($"Task with ID {taskId} not found.");

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return true;
        }

        // MapToDto
        private TasksDto MapToDto(Tasks task)
        {
            var taskItemStatuses = task.TaskItems.Select(ti => ti.Status).ToList();
            var status = TaskStatusHelper.ComputeTaskStatus(taskItemStatuses);

            return new TasksDto
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                Status = status,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                TasksItems = task.TaskItems.Select(ti => new TasksItemDto
                {
                    TaskItemId = ti.TaskItemId,
                    TaskId = ti.TaskId,
                    ItemName = ti.ItemName,
                    Status = ti.Status.ToString(),
                    EmployeeId = ti.EmployeeId,
                    EmployeeName = ti.Employee != null ? $"{ti.Employee.FirstName} {ti.Employee.LastName}" : null,
                    CreatedAt = ti.CreatedAt,
                    UpdatedAt = ti.UpdatedAt
                }).ToList()
            };
        }
    }
}
