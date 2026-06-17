using TaskManagement.Data.DTOs;

namespace TaskManagement.Api.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllEmployeesAsync();
        Task<EmployeeDto> GetEmployeeByIdAsync(int employeeId);
        Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto);
        Task<EmployeeDto> UpdateEmployeeAsync(int employeeId, UpdateEmployeeDto updateEmployeeDto);
        Task<bool> DeleteEmployeeAsync(int employeeId);
    }
}
