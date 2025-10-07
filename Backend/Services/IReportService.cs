namespace HRSystemAPI.Services
{
    public interface IReportService
    {
        Task<byte[]> GenerateEmployeeDirectoryPdf();
        Task<byte[]> GenerateEmployeeDirectoryExcel();
        Task<byte[]> GenerateDepartmentReportPdf();
        Task<byte[]> GenerateDepartmentReportExcel();
        Task<byte[]> GenerateAttendanceReportPdf(DateTime startDate, DateTime endDate);
        Task<byte[]> GenerateAttendanceReportExcel(DateTime startDate, DateTime endDate);
        Task<byte[]> GenerateSalaryReportPdf(string month);
        Task<byte[]> GenerateSalaryReportExcel(string month);
    }
}

