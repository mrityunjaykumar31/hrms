using HRMS.API.DTOs;

namespace HRMS.API.Services
{
    public interface IPdfService
    {
        Task<byte[]> GeneratePayslipPdfAsync(PayslipDto payslip);
        Task<byte[]> GeneratePayrollReportPdfAsync(PayrollSummaryDto summary, List<PayrollDto> payrolls);
        Task<byte[]> GenerateAttendanceReportPdfAsync(List<AttendanceReportDto> attendance);
    }
} 