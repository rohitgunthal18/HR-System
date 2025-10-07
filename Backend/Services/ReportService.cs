using Microsoft.EntityFrameworkCore;
using HRSystemAPI.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;

namespace HRSystemAPI.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<byte[]> GenerateEmployeeDirectoryPdf()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .OrderBy(e => e.EmployeeCode)
                .ToListAsync();

            using var ms = new MemoryStream();
            var document = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
            PdfWriter.GetInstance(document, ms);
            
            document.Open();
            
            // Title
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
            var title = new Paragraph("Employee Directory Report", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(title);

            // Date
            var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var date = new Paragraph($"Generated on: {DateTime.Now:dd-MMM-yyyy HH:mm}", dateFont)
            {
                Alignment = Element.ALIGN_RIGHT,
                SpacingAfter = 10
            };
            document.Add(date);

            // Table
            var table = new PdfPTable(8) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 10, 15, 15, 20, 15, 15, 10, 10 });

            // Header
            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.White);
            var headerCells = new[] { "Code", "Name", "Email", "Phone", "Position", "Department", "Status", "Salary" };
            
            foreach (var header in headerCells)
            {
                var cell = new PdfPCell(new Phrase(header, headerFont))
                {
                    BackgroundColor = new BaseColor(52, 73, 94),
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 5
                };
                table.AddCell(cell);
            }

            // Data
            var dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
            foreach (var emp in employees)
            {
                table.AddCell(new PdfPCell(new Phrase(emp.EmployeeCode, dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase($"{emp.FirstName} {emp.LastName}", dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(emp.Email, dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(emp.Phone, dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(emp.Position, dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(emp.Department?.Name ?? "N/A", dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(emp.Status, dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase($"${emp.Salary:N0}", dataFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
            }

            document.Add(table);
            document.Close();

            return ms.ToArray();
        }

        public async Task<byte[]> GenerateEmployeeDirectoryExcel()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .OrderBy(e => e.EmployeeCode)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Employee Directory");

            // Header
            worksheet.Cell(1, 1).Value = "Employee Code";
            worksheet.Cell(1, 2).Value = "First Name";
            worksheet.Cell(1, 3).Value = "Last Name";
            worksheet.Cell(1, 4).Value = "Email";
            worksheet.Cell(1, 5).Value = "Phone";
            worksheet.Cell(1, 6).Value = "Position";
            worksheet.Cell(1, 7).Value = "Department";
            worksheet.Cell(1, 8).Value = "Date of Joining";
            worksheet.Cell(1, 9).Value = "Status";
            worksheet.Cell(1, 10).Value = "Salary";

            // Style header
            var headerRow = worksheet.Range(1, 1, 1, 10);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#34495e");
            headerRow.Style.Font.FontColor = XLColor.White;

            // Data
            for (int i = 0; i < employees.Count; i++)
            {
                var emp = employees[i];
                var row = i + 2;
                worksheet.Cell(row, 1).Value = emp.EmployeeCode;
                worksheet.Cell(row, 2).Value = emp.FirstName;
                worksheet.Cell(row, 3).Value = emp.LastName;
                worksheet.Cell(row, 4).Value = emp.Email;
                worksheet.Cell(row, 5).Value = emp.Phone;
                worksheet.Cell(row, 6).Value = emp.Position;
                worksheet.Cell(row, 7).Value = emp.Department?.Name ?? "N/A";
                worksheet.Cell(row, 8).Value = emp.DateOfJoining.ToString("dd-MMM-yyyy");
                worksheet.Cell(row, 9).Value = emp.Status;
                worksheet.Cell(row, 10).Value = emp.Salary;
            }

            worksheet.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }

        public async Task<byte[]> GenerateDepartmentReportPdf()
        {
            var departments = await _context.Departments
                .Include(d => d.Employees)
                .ToListAsync();

            using var ms = new MemoryStream();
            var document = new Document(PageSize.A4, 25, 25, 30, 30);
            PdfWriter.GetInstance(document, ms);
            
            document.Open();
            
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
            var title = new Paragraph("Department Report", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(title);

            var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var date = new Paragraph($"Generated on: {DateTime.Now:dd-MMM-yyyy HH:mm}", dateFont)
            {
                Alignment = Element.ALIGN_RIGHT,
                SpacingAfter = 10
            };
            document.Add(date);

            var table = new PdfPTable(4) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 25, 30, 25, 20 });

            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.White);
            var headerCells = new[] { "Department", "Manager", "Description", "Employee Count" };
            
            foreach (var header in headerCells)
            {
                var cell = new PdfPCell(new Phrase(header, headerFont))
                {
                    BackgroundColor = new BaseColor(52, 73, 94),
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 5
                };
                table.AddCell(cell);
            }

            var dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            foreach (var dept in departments)
            {
                table.AddCell(new PdfPCell(new Phrase(dept.Name, dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(dept.ManagerName, dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(dept.Description, dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(dept.Employees.Count.ToString(), dataFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_CENTER });
            }

            document.Add(table);
            document.Close();

            return ms.ToArray();
        }

        public async Task<byte[]> GenerateDepartmentReportExcel()
        {
            var departments = await _context.Departments
                .Include(d => d.Employees)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Departments");

            worksheet.Cell(1, 1).Value = "Department";
            worksheet.Cell(1, 2).Value = "Manager";
            worksheet.Cell(1, 3).Value = "Description";
            worksheet.Cell(1, 4).Value = "Employee Count";

            var headerRow = worksheet.Range(1, 1, 1, 4);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#34495e");
            headerRow.Style.Font.FontColor = XLColor.White;

            for (int i = 0; i < departments.Count; i++)
            {
                var dept = departments[i];
                var row = i + 2;
                worksheet.Cell(row, 1).Value = dept.Name;
                worksheet.Cell(row, 2).Value = dept.ManagerName;
                worksheet.Cell(row, 3).Value = dept.Description;
                worksheet.Cell(row, 4).Value = dept.Employees.Count;
            }

            worksheet.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }

        public async Task<byte[]> GenerateAttendanceReportPdf(DateTime startDate, DateTime endDate)
        {
            var attendances = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date >= startDate && a.Date <= endDate)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.Employee!.EmployeeCode)
                .ToListAsync();

            using var ms = new MemoryStream();
            var document = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
            PdfWriter.GetInstance(document, ms);
            
            document.Open();
            
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
            var title = new Paragraph("Attendance Report", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 10
            };
            document.Add(title);

            var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var dateRange = new Paragraph($"Period: {startDate:dd-MMM-yyyy} to {endDate:dd-MMM-yyyy}", dateFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(dateRange);

            var table = new PdfPTable(6) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 15, 25, 15, 15, 15, 15 });

            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.White);
            var headerCells = new[] { "Employee Code", "Name", "Date", "Check-In", "Check-Out", "Status" };
            
            foreach (var header in headerCells)
            {
                var cell = new PdfPCell(new Phrase(header, headerFont))
                {
                    BackgroundColor = new BaseColor(52, 73, 94),
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 5
                };
                table.AddCell(cell);
            }

            var dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
            foreach (var att in attendances)
            {
                table.AddCell(new PdfPCell(new Phrase(att.Employee?.EmployeeCode ?? "N/A", dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase($"{att.Employee?.FirstName} {att.Employee?.LastName}", dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(att.Date.ToString("dd-MMM-yyyy"), dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(att.CheckInTime?.ToString(@"hh\:mm") ?? "-", dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(att.CheckOutTime?.ToString(@"hh\:mm") ?? "-", dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(att.Status, dataFont)) { Padding = 5 });
            }

            document.Add(table);
            document.Close();

            return ms.ToArray();
        }

        public async Task<byte[]> GenerateAttendanceReportExcel(DateTime startDate, DateTime endDate)
        {
            var attendances = await _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date >= startDate && a.Date <= endDate)
                .OrderBy(a => a.Date)
                .ThenBy(a => a.Employee!.EmployeeCode)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Attendance");

            worksheet.Cell(1, 1).Value = "Employee Code";
            worksheet.Cell(1, 2).Value = "Name";
            worksheet.Cell(1, 3).Value = "Date";
            worksheet.Cell(1, 4).Value = "Check-In";
            worksheet.Cell(1, 5).Value = "Check-Out";
            worksheet.Cell(1, 6).Value = "Status";

            var headerRow = worksheet.Range(1, 1, 1, 6);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#34495e");
            headerRow.Style.Font.FontColor = XLColor.White;

            for (int i = 0; i < attendances.Count; i++)
            {
                var att = attendances[i];
                var row = i + 2;
                worksheet.Cell(row, 1).Value = att.Employee?.EmployeeCode ?? "N/A";
                worksheet.Cell(row, 2).Value = $"{att.Employee?.FirstName} {att.Employee?.LastName}";
                worksheet.Cell(row, 3).Value = att.Date.ToString("dd-MMM-yyyy");
                worksheet.Cell(row, 4).Value = att.CheckInTime?.ToString(@"hh\:mm") ?? "-";
                worksheet.Cell(row, 5).Value = att.CheckOutTime?.ToString(@"hh\:mm") ?? "-";
                worksheet.Cell(row, 6).Value = att.Status;
            }

            worksheet.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }

        public async Task<byte[]> GenerateSalaryReportPdf(string month)
        {
            var salaries = await _context.SalaryRecords
                .Include(s => s.Employee)
                .Where(s => s.Month == month)
                .OrderBy(s => s.Employee!.EmployeeCode)
                .ToListAsync();

            using var ms = new MemoryStream();
            var document = new Document(PageSize.A4.Rotate(), 25, 25, 30, 30);
            PdfWriter.GetInstance(document, ms);
            
            document.Open();
            
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
            var title = new Paragraph("Salary Report", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 10
            };
            document.Add(title);

            var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var monthPara = new Paragraph($"Month: {month}", dateFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 20
            };
            document.Add(monthPara);

            var table = new PdfPTable(7) { WidthPercentage = 100 };
            table.SetWidths(new float[] { 12, 20, 15, 13, 13, 15, 12 });

            var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.White);
            var headerCells = new[] { "Emp Code", "Name", "Basic Salary", "Allowances", "Deductions", "Net Salary", "Status" };
            
            foreach (var header in headerCells)
            {
                var cell = new PdfPCell(new Phrase(header, headerFont))
                {
                    BackgroundColor = new BaseColor(52, 73, 94),
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 5
                };
                table.AddCell(cell);
            }

            var dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
            foreach (var sal in salaries)
            {
                table.AddCell(new PdfPCell(new Phrase(sal.Employee?.EmployeeCode ?? "N/A", dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase($"{sal.Employee?.FirstName} {sal.Employee?.LastName}", dataFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase($"${sal.BasicSalary:N2}", dataFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase($"${sal.Allowances:N2}", dataFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase($"${sal.Deductions:N2}", dataFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase($"${sal.NetSalary:N2}", dataFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase(sal.Status, dataFont)) { Padding = 5 });
            }

            document.Add(table);
            document.Close();

            return ms.ToArray();
        }

        public async Task<byte[]> GenerateSalaryReportExcel(string month)
        {
            var salaries = await _context.SalaryRecords
                .Include(s => s.Employee)
                .Where(s => s.Month == month)
                .OrderBy(s => s.Employee!.EmployeeCode)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Salary Report");

            worksheet.Cell(1, 1).Value = "Employee Code";
            worksheet.Cell(1, 2).Value = "Name";
            worksheet.Cell(1, 3).Value = "Basic Salary";
            worksheet.Cell(1, 4).Value = "Allowances";
            worksheet.Cell(1, 5).Value = "Deductions";
            worksheet.Cell(1, 6).Value = "Net Salary";
            worksheet.Cell(1, 7).Value = "Payment Date";
            worksheet.Cell(1, 8).Value = "Status";

            var headerRow = worksheet.Range(1, 1, 1, 8);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#34495e");
            headerRow.Style.Font.FontColor = XLColor.White;

            for (int i = 0; i < salaries.Count; i++)
            {
                var sal = salaries[i];
                var row = i + 2;
                worksheet.Cell(row, 1).Value = sal.Employee?.EmployeeCode ?? "N/A";
                worksheet.Cell(row, 2).Value = $"{sal.Employee?.FirstName} {sal.Employee?.LastName}";
                worksheet.Cell(row, 3).Value = sal.BasicSalary;
                worksheet.Cell(row, 4).Value = sal.Allowances;
                worksheet.Cell(row, 5).Value = sal.Deductions;
                worksheet.Cell(row, 6).Value = sal.NetSalary;
                worksheet.Cell(row, 7).Value = sal.PaymentDate.ToString("dd-MMM-yyyy");
                worksheet.Cell(row, 8).Value = sal.Status;
            }

            worksheet.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            return ms.ToArray();
        }
    }
}

