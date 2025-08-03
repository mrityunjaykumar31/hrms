using HRMS.API.Models;

namespace HRMS.API.Repositories
{
    public interface IPayrollRepository
    {
        Task<IEnumerable<Payroll>> GetAllAsync();
        Task<Payroll?> GetByIdAsync(int id);
        Task<IEnumerable<Payroll>> GetByEmployeeIdAsync(int employeeId);
        Task<IEnumerable<Payroll>> GetByPeriodAsync(DateTime payPeriod);
        Task<Payroll> AddAsync(Payroll payroll);
        Task<Payroll> UpdateAsync(Payroll payroll);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<SalaryComponent>> GetSalaryComponentsAsync(int payrollId);
        Task<SalaryComponent> AddSalaryComponentAsync(SalaryComponent component);
        Task<bool> DeleteSalaryComponentAsync(int componentId);
    }
} 