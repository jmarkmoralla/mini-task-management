using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Data.Context;
using TaskManagement.Data.DTOs;
using TaskManagement.Data.Entities;
using TaskManagement.Data;

namespace TaskManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaskItemsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Create a new task item for a specific task
        /// </summary>
        [HttpPost("~/api/tasks/{taskId}/items")]
        public async Task<ActionResult<TasksItemDto>> CreateTaskItem(int taskId, [FromBody] CreateTasksItemDto createTasksItemDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var task = await _context.Tasks.FindAsync(taskId);
                if (task == null)
                    return NotFound(new { message = $"Task with ID {taskId} not found." });

                if (createTasksItemDto.EmployeeId.HasValue)
                {
                    var emp = await _context.Employees.FindAsync(createTasksItemDto.EmployeeId);
                    if (emp == null)
                        return NotFound(new { message = $"Employee with ID {createTasksItemDto.EmployeeId} not found." });
                }

                var taskItem = new TasksItem
                {
                    TaskId = taskId,
                    ItemName = createTasksItemDto.ItemName,
                    Status = TaskItemStatus.New,
                    EmployeeId = createTasksItemDto.EmployeeId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.TaskItems.Add(taskItem);
                await _context.SaveChangesAsync();

                var employee = await _context.Employees.FindAsync(taskItem.EmployeeId);
                var dto = MapToDto(taskItem, employee);

                return CreatedAtAction(nameof(GetTaskItemById), new { id = taskItem.TaskItemId }, dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get task item by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<TasksItemDto>> GetTaskItemById(int id)
        {
            try
            {
                var taskItem = await _context.TaskItems
                    .Include(ti => ti.Employee)
                    .FirstOrDefaultAsync(ti => ti.TaskItemId == id);

                if (taskItem == null)
                    return NotFound(new { message = $"TaskItem with ID {id} not found." });

                var dto = MapToDto(taskItem, taskItem.Employee);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update a task item
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<TasksItemDto>> UpdateTaskItem(int id, [FromBody] UpdateTasksItemDto updateTasksItemDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var taskItem = await _context.TaskItems.FindAsync(id);
                if (taskItem == null)
                    return NotFound(new { message = $"TaskItem with ID {id} not found." });

                if (updateTasksItemDto.EmployeeId.HasValue)
                {
                    var emp = await _context.Employees.FindAsync(updateTasksItemDto.EmployeeId);
                    if (emp == null)
                        return NotFound(new { message = $"Employee with ID {updateTasksItemDto.EmployeeId} not found." });
                }

                taskItem.ItemName = updateTasksItemDto.ItemName;

                if (Enum.TryParse<TaskItemStatus>(updateTasksItemDto.Status, out var status))
                {
                    taskItem.Status = status;
                }

                taskItem.EmployeeId = updateTasksItemDto.EmployeeId;
                taskItem.UpdatedAt = DateTime.UtcNow;

                _context.TaskItems.Update(taskItem);
                await _context.SaveChangesAsync();

                var employee = await _context.Employees.FindAsync(taskItem.EmployeeId);
                var dto = MapToDto(taskItem, employee);

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Delete a task item
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTaskItem(int id)
        {
            try
            {
                var taskItem = await _context.TaskItems.FindAsync(id);
                if (taskItem == null)
                    return NotFound(new { message = $"TaskItem with ID {id} not found." });

                _context.TaskItems.Remove(taskItem);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }


        // MapToDto
        private TasksItemDto MapToDto(TasksItem taskItem, Employee employee)
        {
            return new TasksItemDto
            {
                TaskItemId = taskItem.TaskItemId,
                TaskId = taskItem.TaskId,
                ItemName = taskItem.ItemName,
                Status = taskItem.Status.ToString(),
                EmployeeId = taskItem.EmployeeId,
                EmployeeName = employee != null ? $"{employee.FirstName} {employee.LastName}" : null,
                CreatedAt = taskItem.CreatedAt,
                UpdatedAt = taskItem.UpdatedAt
            };
        }
    }
}
