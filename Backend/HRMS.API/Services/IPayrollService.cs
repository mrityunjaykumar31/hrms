using HRMS.API.DTOs;

namespace HRMS.API.Services
{
    public interface IPayrollService
    {
        Task<List<PayrollDto>> GetAllPayrollsAsync();
        Task<List<PayrollDto>> GetPayrollsByEmployeeAsync(int employeeId);
        Task<List<PayrollDto>> GetPayrollsByPeriodAsync(DateTime payPeriod);
        Task<PayrollDto?> GetPayrollByIdAsync(int id);
        Task<PayrollDto> CreatePayrollAsync(CreatePayrollDto createPayrollDto, string generatedBy);
        Task<List<PayrollDto>> GeneratePayrollAsync(GeneratePayrollDto generatePayrollDto, string generatedBy);
        Task<PayrollDto> UpdatePayrollAsync(int id, CreatePayrollDto updatePayrollDto);
        Task<bool> DeletePayrollAsync(int id);
        Task<PayrollSummaryDto> GetPayrollSummaryAsync(DateTime payPeriod);
        Task<PayslipDto> GetPayslipAsync(int payrollId);
        Task<byte[]> GeneratePayslipPdfAsync(int payrollId);
        Task<bool> MarkPayrollAsPaidAsync(int id);
        Task<List<SalaryComponentDto>> GetSalaryComponentsAsync(int payrollId);
    }
} 