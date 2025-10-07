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
    public class AttendanceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AttendanceController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetAttendances([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var query = _context.Attendances
                .Include(a => a.Employee)
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(a => a.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(a => a.Date <= endDate.Value);
            }

            var attendances = await query
                .Select(a => new AttendanceDto
                {
                    Id = a.Id,
                    EmployeeId = a.EmployeeId,
                    EmployeeName = $"{a.Employee!.FirstName} {a.Employee.LastName}",
                    EmployeeCode = a.Employee.EmployeeCode,
                    Date = a.Date,
                    CheckInTime = a.CheckInTime,
                    CheckOutTime = a.CheckOutTime,
                    Status = a.Status,
                    Remarks = a.Remarks
                })
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return Ok(attendances);
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetEmployeeAttendances(int employeeId)
        {
            var attendances = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.EmployeeId == employeeId)
                .Select(a => new AttendanceDto
                {
                    Id = a.Id,
                    EmployeeId = a.EmployeeId,
                    EmployeeName = $"{a.Employee!.FirstName} {a.Employee.LastName}",
                    EmployeeCode = a.Employee.EmployeeCode,
                    Date = a.Date,
                    CheckInTime = a.CheckInTime,
                    CheckOutTime = a.CheckOutTime,
                    Status = a.Status,
                    Remarks = a.Remarks
                })
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            return Ok(attendances);
        }

        [HttpPost]
        public async Task<ActionResult<Attendance>> CreateAttendance([FromBody] Attendance attendance)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if attendance already exists for this employee on this date
            var existingAttendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.EmployeeId == attendance.EmployeeId && a.Date.Date == attendance.Date.Date);

            if (existingAttendance != null)
            {
                return Conflict(new { message = "Attendance already exists for this employee on this date" });
            }

            attendance.CreatedAt = DateTime.UtcNow;
            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAttendances), new { id = attendance.Id }, attendance);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAttendance(int id, [FromBody] Attendance attendance)
        {
            if (id != attendance.Id)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            var existingAttendance = await _context.Attendances.FindAsync(id);
            if (existingAttendance == null)
            {
                return NotFound(new { message = "Attendance record not found" });
            }

            existingAttendance.Date = attendance.Date;
            existingAttendance.CheckInTime = attendance.CheckInTime;
            existingAttendance.CheckOutTime = attendance.CheckOutTime;
            existingAttendance.Status = attendance.Status;
            existingAttendance.Remarks = attendance.Remarks;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Attendance updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAttendance(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null)
            {
                return NotFound(new { message = "Attendance record not found" });
            }

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Attendance deleted successfully" });
        }
    }
}

