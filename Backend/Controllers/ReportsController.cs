using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HRSystemAPI.Services;

namespace HRSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("employee-directory/pdf")]
        public async Task<IActionResult> GetEmployeeDirectoryPdf()
        {
            var pdfBytes = await _reportService.GenerateEmployeeDirectoryPdf();
            return File(pdfBytes, "application/pdf", $"EmployeeDirectory_{DateTime.Now:yyyyMMdd}.pdf");
        }

        [HttpGet("employee-directory/excel")]
        public async Task<IActionResult> GetEmployeeDirectoryExcel()
        {
            var excelBytes = await _reportService.GenerateEmployeeDirectoryExcel();
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"EmployeeDirectory_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        [HttpGet("departments/pdf")]
        public async Task<IActionResult> GetDepartmentReportPdf()
        {
            var pdfBytes = await _reportService.GenerateDepartmentReportPdf();
            return File(pdfBytes, "application/pdf", $"DepartmentReport_{DateTime.Now:yyyyMMdd}.pdf");
        }

        [HttpGet("departments/excel")]
        public async Task<IActionResult> GetDepartmentReportExcel()
        {
            var excelBytes = await _reportService.GenerateDepartmentReportExcel();
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DepartmentReport_{DateTime.Now:yyyyMMdd}.xlsx");
        }

        [HttpGet("attendance/pdf")]
        public async Task<IActionResult> GetAttendanceReportPdf([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var pdfBytes = await _reportService.GenerateAttendanceReportPdf(startDate, endDate);
            return File(pdfBytes, "application/pdf", $"AttendanceReport_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.pdf");
        }

        [HttpGet("attendance/excel")]
        public async Task<IActionResult> GetAttendanceReportExcel([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var excelBytes = await _reportService.GenerateAttendanceReportExcel(startDate, endDate);
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"AttendanceReport_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.xlsx");
        }

        [HttpGet("salary/pdf")]
        public async Task<IActionResult> GetSalaryReportPdf([FromQuery] string month)
        {
            if (string.IsNullOrEmpty(month))
            {
                return BadRequest(new { message = "Month parameter is required (format: YYYY-MM)" });
            }

            var pdfBytes = await _reportService.GenerateSalaryReportPdf(month);
            return File(pdfBytes, "application/pdf", $"SalaryReport_{month}.pdf");
        }

        [HttpGet("salary/excel")]
        public async Task<IActionResult> GetSalaryReportExcel([FromQuery] string month)
        {
            if (string.IsNullOrEmpty(month))
            {
                return BadRequest(new { message = "Month parameter is required (format: YYYY-MM)" });
            }

            var excelBytes = await _reportService.GenerateSalaryReportExcel(month);
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"SalaryReport_{month}.xlsx");
        }
    }
}

