using TaskManagement.Data.DTOs;

namespace TaskManagement.Api.Services
{
    public interface ITasksService
    {
        Task<List<TasksDto>> GetAllTasksAsync();
        Task<TasksDto> GetTaskByIdAsync(int taskId);
        Task<TasksDto> CreateTaskAsync(CreateTaskDto createTaskDto);
        Task<TasksDto> UpdateTaskAsync(int taskId, UpdateTaskDto updateTaskDto);
        Task<bool> DeleteTaskAsync(int taskId);
    }
}
