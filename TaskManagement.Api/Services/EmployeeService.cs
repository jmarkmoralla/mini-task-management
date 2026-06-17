using Microsoft.EntityFrameworkCore;
using TaskManagement.Data.Context;
using TaskManagement.Data.DTOs;
using TaskManagement.Data.Entities;

namespace TaskManagement.Api.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeDto>> GetAllEmployeesAsync()
        {
            var employees = await _context.Employees.ToListAsync();
            return employees.Select(MapToDto).ToList();
        }

        public async Task<EmployeeDto> GetEmployeeByIdAsync(int employeeId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);

            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found.");

            return MapToDto(employee);
        }

        public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto createEmployeeDto)
        {
            var employee = new Employee
            {
                EmployeeNo = createEmployeeDto.EmployeeNo,
                FirstName = createEmployeeDto.FirstName,
                LastName = createEmployeeDto.LastName,
                Email = createEmployeeDto.Email,
                IsActive = createEmployeeDto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return MapToDto(employee);
        }

        public async Task<EmployeeDto> UpdateEmployeeAsync(int employeeId, UpdateEmployeeDto updateEmployeeDto)
        {
            var employee = await _context.Employees.FindAsync(employeeId);

            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found.");

            employee.EmployeeNo = updateEmployeeDto.EmployeeNo;
            employee.FirstName = updateEmployeeDto.FirstName;
            employee.LastName = updateEmployeeDto.LastName;
            employee.Email = updateEmployeeDto.Email;
            employee.IsActive = updateEmployeeDto.IsActive;
            employee.UpdatedAt = DateTime.UtcNow;

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            return MapToDto(employee);
        }

        public async Task<bool> DeleteEmployeeAsync(int employeeId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);

            if (employee == null)
                throw new KeyNotFoundException($"Employee with ID {employeeId} not found.");

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return true;
        }

        // MapToDto
        private EmployeeDto MapToDto(Employee employee)
        {
            return new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                EmployeeNo = employee.EmployeeNo,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Email = employee.Email,
                IsActive = employee.IsActive,
                CreatedAt = employee.CreatedAt,
                UpdatedAt = employee.UpdatedAt
            };
        }
    }
}
