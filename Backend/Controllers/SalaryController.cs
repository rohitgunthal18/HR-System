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
    public class SalaryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SalaryController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalaryDto>>> GetSalaryRecords([FromQuery] string? month)
        {
            var query = _context.SalaryRecords
                .Include(s => s.Employee)
                .AsQueryable();

            if (!string.IsNullOrEmpty(month))
            {
                query = query.Where(s => s.Month == month);
            }

            var salaries = await query
                .Select(s => new SalaryDto
                {
                    Id = s.Id,
                    EmployeeId = s.EmployeeId,
                    EmployeeName = $"{s.Employee!.FirstName} {s.Employee.LastName}",
                    EmployeeCode = s.Employee.EmployeeCode,
                    BasicSalary = s.BasicSalary,
                    Allowances = s.Allowances,
                    Deductions = s.Deductions,
                    NetSalary = s.NetSalary,
                    PaymentDate = s.PaymentDate,
                    Month = s.Month,
                    Status = s.Status,
                    Remarks = s.Remarks
                })
                .OrderByDescending(s => s.Month)
                .ToListAsync();

            return Ok(salaries);
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IEnumerable<SalaryDto>>> GetEmployeeSalaryRecords(int employeeId)
        {
            var salaries = await _context.SalaryRecords
                .Include(s => s.Employee)
                .Where(s => s.EmployeeId == employeeId)
                .Select(s => new SalaryDto
                {
                    Id = s.Id,
                    EmployeeId = s.EmployeeId,
                    EmployeeName = $"{s.Employee!.FirstName} {s.Employee.LastName}",
                    EmployeeCode = s.Employee.EmployeeCode,
                    BasicSalary = s.BasicSalary,
                    Allowances = s.Allowances,
                    Deductions = s.Deductions,
                    NetSalary = s.NetSalary,
                    PaymentDate = s.PaymentDate,
                    Month = s.Month,
                    Status = s.Status,
                    Remarks = s.Remarks
                })
                .OrderByDescending(s => s.Month)
                .ToListAsync();

            return Ok(salaries);
        }

        [HttpPost]
        public async Task<ActionResult<SalaryRecord>> CreateSalaryRecord([FromBody] SalaryRecord salaryRecord)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            salaryRecord.CreatedAt = DateTime.UtcNow;
            _context.SalaryRecords.Add(salaryRecord);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSalaryRecords), new { id = salaryRecord.Id }, salaryRecord);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSalaryRecord(int id, [FromBody] SalaryRecord salaryRecord)
        {
            if (id != salaryRecord.Id)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            var existingSalary = await _context.SalaryRecords.FindAsync(id);
            if (existingSalary == null)
            {
                return NotFound(new { message = "Salary record not found" });
            }

            existingSalary.BasicSalary = salaryRecord.BasicSalary;
            existingSalary.Allowances = salaryRecord.Allowances;
            existingSalary.Deductions = salaryRecord.Deductions;
            existingSalary.NetSalary = salaryRecord.NetSalary;
            existingSalary.PaymentDate = salaryRecord.PaymentDate;
            existingSalary.Month = salaryRecord.Month;
            existingSalary.Status = salaryRecord.Status;
            existingSalary.Remarks = salaryRecord.Remarks;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Salary record updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSalaryRecord(int id)
        {
            var salaryRecord = await _context.SalaryRecords.FindAsync(id);
            if (salaryRecord == null)
            {
                return NotFound(new { message = "Salary record not found" });
            }

            _context.SalaryRecords.Remove(salaryRecord);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Salary record deleted successfully" });
        }
    }
}

