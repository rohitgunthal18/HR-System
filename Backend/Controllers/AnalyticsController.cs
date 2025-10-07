using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRSystemAPI.Data;

namespace HRSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AnalyticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("hiring-trends")]
        public async Task<ActionResult> GetHiringTrends([FromQuery] int months = 12)
        {
            var startDate = DateTime.UtcNow.AddMonths(-months);
            
            var hiringData = await _context.Employees
                .Where(e => e.DateOfJoining >= startDate)
                .GroupBy(e => new { e.DateOfJoining.Year, e.DateOfJoining.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    Count = g.Count(),
                    Employees = g.Select(e => new
                    {
                        e.Id,
                        e.EmployeeCode,
                        Name = $"{e.FirstName} {e.LastName}",
                        e.Position,
                        Department = e.Department!.Name,
                        e.DateOfJoining
                    }).ToList()
                })
                .OrderBy(g => g.Year)
                .ThenBy(g => g.Month)
                .ToListAsync();

            return Ok(new
            {
                TotalHired = hiringData.Sum(h => h.Count),
                HiringByMonth = hiringData
            });
        }

        [HttpGet("department-growth")]
        public async Task<ActionResult> GetDepartmentGrowth()
        {
            var departmentStats = await _context.Departments
                .Include(d => d.Employees)
                .Select(d => new
                {
                    d.Id,
                    d.Name,
                    d.ManagerName,
                    CurrentEmployees = d.Employees.Count(e => e.Status == "Active"),
                    TotalEmployees = d.Employees.Count,
                    InactiveEmployees = d.Employees.Count(e => e.Status != "Active"),
                    RecentHires = d.Employees.Count(e => e.DateOfJoining >= DateTime.UtcNow.AddMonths(-3)),
                    AverageSalary = d.Employees.Any() ? d.Employees.Average(e => e.Salary) : 0,
                    HiringTrendLast6Months = d.Employees
                        .Where(e => e.DateOfJoining >= DateTime.UtcNow.AddMonths(-6))
                        .GroupBy(e => new { e.DateOfJoining.Year, e.DateOfJoining.Month })
                        .Select(g => new
                        {
                            Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                            Count = g.Count()
                        })
                        .ToList()
                })
                .OrderByDescending(d => d.CurrentEmployees)
                .ToListAsync();

            return Ok(departmentStats);
        }

        [HttpGet("attendance-patterns")]
        public async Task<ActionResult> GetAttendancePatterns([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            var start = startDate ?? DateTime.UtcNow.AddMonths(-1);
            var end = endDate ?? DateTime.UtcNow;

            var attendanceData = await _context.Attendances
                .Where(a => a.Date >= start && a.Date <= end)
                .GroupBy(a => a.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count(),
                    Percentage = 0.0 // Will calculate after
                })
                .ToListAsync();

            var total = attendanceData.Sum(a => a.Count);
            var result = attendanceData.Select(a => new
            {
                a.Status,
                a.Count,
                Percentage = total > 0 ? Math.Round((double)a.Count / total * 100, 2) : 0
            }).ToList();

            // Daily attendance summary
            var dailySummary = await _context.Attendances
                .Where(a => a.Date >= start && a.Date <= end)
                .GroupBy(a => a.Date.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Present = g.Count(a => a.Status == "Present"),
                    Absent = g.Count(a => a.Status == "Absent"),
                    Leave = g.Count(a => a.Status == "Leave"),
                    HalfDay = g.Count(a => a.Status == "Half-Day"),
                    Total = g.Count()
                })
                .OrderBy(d => d.Date)
                .ToListAsync();

            // Employee attendance summary
            var employeeAttendance = await _context.Employees
                .Select(e => new
                {
                    e.Id,
                    e.EmployeeCode,
                    Name = $"{e.FirstName} {e.LastName}",
                    Department = e.Department!.Name,
                    TotalDays = e.Attendances.Count(a => a.Date >= start && a.Date <= end),
                    PresentDays = e.Attendances.Count(a => a.Date >= start && a.Date <= end && a.Status == "Present"),
                    AbsentDays = e.Attendances.Count(a => a.Date >= start && a.Date <= end && a.Status == "Absent"),
                    LeaveDays = e.Attendances.Count(a => a.Date >= start && a.Date <= end && a.Status == "Leave"),
                    AttendanceRate = e.Attendances.Count(a => a.Date >= start && a.Date <= end) > 0
                        ? Math.Round((double)e.Attendances.Count(a => a.Date >= start && a.Date <= end && a.Status == "Present") / 
                          e.Attendances.Count(a => a.Date >= start && a.Date <= end) * 100, 2)
                        : 0
                })
                .Where(e => e.TotalDays > 0)
                .OrderByDescending(e => e.AttendanceRate)
                .ToListAsync();

            return Ok(new
            {
                Period = new { Start = start, End = end },
                StatusSummary = result,
                DailySummary = dailySummary,
                EmployeeAttendance = employeeAttendance
            });
        }

        [HttpGet("performance-metrics")]
        public async Task<ActionResult> GetPerformanceMetrics()
        {
            var totalEmployees = await _context.Employees.CountAsync();
            var activeEmployees = await _context.Employees.CountAsync(e => e.Status == "Active");
            var totalDepartments = await _context.Departments.CountAsync();

            // Attendance metrics for current month
            var currentMonth = DateTime.UtcNow.Month;
            var currentYear = DateTime.UtcNow.Year;
            var monthAttendance = await _context.Attendances
                .Where(a => a.Date.Month == currentMonth && a.Date.Year == currentYear)
                .ToListAsync();

            var attendanceRate = monthAttendance.Count > 0
                ? Math.Round((double)monthAttendance.Count(a => a.Status == "Present") / monthAttendance.Count * 100, 2)
                : 0;

            // Salary metrics
            var totalSalaryExpense = await _context.Employees
                .Where(e => e.Status == "Active")
                .SumAsync(e => e.Salary);

            var avgSalary = activeEmployees > 0
                ? totalSalaryExpense / activeEmployees
                : 0;

            // Department distribution
            var departmentDistribution = await _context.Departments
                .Include(d => d.Employees)
                .Select(d => new
                {
                    d.Name,
                    EmployeeCount = d.Employees.Count(e => e.Status == "Active"),
                    Percentage = 0.0 // Calculate after
                })
                .ToListAsync();

            departmentDistribution = departmentDistribution.Select(d => new
            {
                d.Name,
                d.EmployeeCount,
                Percentage = activeEmployees > 0 ? Math.Round((double)d.EmployeeCount / activeEmployees * 100, 2) : 0
            }).ToList();

            // Recent hires (last 30 days)
            var recentHires = await _context.Employees
                .Where(e => e.DateOfJoining >= DateTime.UtcNow.AddDays(-30))
                .CountAsync();

            // Gender distribution
            var genderDistribution = await _context.Employees
                .Where(e => e.Status == "Active")
                .GroupBy(e => e.Gender)
                .Select(g => new
                {
                    Gender = g.Key,
                    Count = g.Count(),
                    Percentage = 0.0
                })
                .ToListAsync();

            genderDistribution = genderDistribution.Select(g => new
            {
                g.Gender,
                g.Count,
                Percentage = activeEmployees > 0 ? Math.Round((double)g.Count / activeEmployees * 100, 2) : 0
            }).ToList();

            return Ok(new
            {
                Overview = new
                {
                    TotalEmployees = totalEmployees,
                    ActiveEmployees = activeEmployees,
                    TotalDepartments = totalDepartments,
                    RecentHires = recentHires,
                    AttendanceRate = attendanceRate,
                    TotalSalaryExpense = totalSalaryExpense,
                    AverageSalary = avgSalary
                },
                DepartmentDistribution = departmentDistribution,
                GenderDistribution = genderDistribution
            });
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult> GetDashboardStats()
        {
            var totalEmployees = await _context.Employees.CountAsync();
            var activeEmployees = await _context.Employees.CountAsync(e => e.Status == "Active");
            var totalDepartments = await _context.Departments.CountAsync();

            var today = DateTime.UtcNow.Date;
            var todayAttendance = await _context.Attendances
                .Where(a => a.Date.Date == today)
                .CountAsync();

            var presentToday = await _context.Attendances
                .Where(a => a.Date.Date == today && a.Status == "Present")
                .CountAsync();

            var recentEmployees = await _context.Employees
                .Include(e => e.Department)
                .OrderByDescending(e => e.CreatedAt)
                .Take(5)
                .Select(e => new
                {
                    e.Id,
                    e.EmployeeCode,
                    Name = $"{e.FirstName} {e.LastName}",
                    e.Position,
                    Department = e.Department!.Name,
                    e.Status,
                    e.DateOfJoining
                })
                .ToListAsync();

            return Ok(new
            {
                TotalEmployees = totalEmployees,
                ActiveEmployees = activeEmployees,
                TotalDepartments = totalDepartments,
                TodayAttendance = todayAttendance,
                PresentToday = presentToday,
                RecentEmployees = recentEmployees
            });
        }
    }
}

