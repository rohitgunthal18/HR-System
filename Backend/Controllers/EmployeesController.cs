using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRSystemAPI.Data;
using HRSystemAPI.Models;

namespace HRSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    Position = e.Position,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department!.Name,
                    DateOfJoining = e.DateOfJoining,
                    DateOfBirth = e.DateOfBirth,
                    Address = e.Address,
                    Status = e.Status,
                    Salary = e.Salary,
                    Gender = e.Gender
                })
                .ToListAsync();

            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .Include(e => e.Department)
                .Where(e => e.Id == id)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    Email = e.Email,
                    Phone = e.Phone,
                    Position = e.Position,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department!.Name,
                    DateOfJoining = e.DateOfJoining,
                    DateOfBirth = e.DateOfBirth,
                    Address = e.Address,
                    Status = e.Status,
                    Salary = e.Salary,
                    Gender = e.Gender
                })
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            return Ok(employee);
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            employee.CreatedAt = DateTime.UtcNow;
            employee.UpdatedAt = DateTime.UtcNow;

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, employee);
        }

        [HttpPost("bulk")]
        public async Task<ActionResult> CreateEmployeesBulk([FromBody] List<Employee> employees)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            foreach (var employee in employees)
            {
                employee.CreatedAt = DateTime.UtcNow;
                employee.UpdatedAt = DateTime.UtcNow;
            }

            _context.Employees.AddRange(employees);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{employees.Count} employees created successfully" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            var existingEmployee = await _context.Employees.FindAsync(id);
            if (existingEmployee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            existingEmployee.EmployeeCode = employee.EmployeeCode;
            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Email = employee.Email;
            existingEmployee.Phone = employee.Phone;
            existingEmployee.Position = employee.Position;
            existingEmployee.DepartmentId = employee.DepartmentId;
            existingEmployee.DateOfJoining = employee.DateOfJoining;
            existingEmployee.DateOfBirth = employee.DateOfBirth;
            existingEmployee.Address = employee.Address;
            existingEmployee.Status = employee.Status;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.Gender = employee.Gender;
            existingEmployee.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Employee updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound(new { message = "Employee not found" });
            }

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Employee deleted successfully" });
        }

        [HttpPost("delete-bulk")]
        public async Task<IActionResult> DeleteEmployeesBulk([FromBody] List<int> ids)
        {
            var employees = await _context.Employees.Where(e => ids.Contains(e.Id)).ToListAsync();
            
            if (employees.Count == 0)
            {
                return NotFound(new { message = "No employees found" });
            }

            _context.Employees.RemoveRange(employees);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"{employees.Count} employees deleted successfully" });
        }
    }
}

