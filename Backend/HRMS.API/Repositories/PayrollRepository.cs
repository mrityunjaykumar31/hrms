using HRMS.API.Models;
using HRMS.API.Data;
using Microsoft.EntityFrameworkCore;

namespace HRMS.API.Repositories
{
    public class PayrollRepository : IPayrollRepository
    {
        private readonly ApplicationDbContext _context;

        public PayrollRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payroll>> GetAllAsync()
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.SalaryComponents)
                .OrderByDescending(p => p.PayPeriod)
                .ToListAsync();
        }

        public async Task<Payroll?> GetByIdAsync(int id)
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.SalaryComponents)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Payroll>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.SalaryComponents)
                .Where(p => p.EmployeeId == employeeId)
                .OrderByDescending(p => p.PayPeriod)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payroll>> GetByPeriodAsync(DateTime payPeriod)
        {
            return await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.SalaryComponents)
                .Where(p => p.PayPeriod.Month == payPeriod.Month && p.PayPeriod.Year == payPeriod.Year)
                .OrderBy(p => p.Employee.FirstName)
                .ToListAsync();
        }

        public async Task<Payroll> AddAsync(Payroll payroll)
        {
            _context.Payrolls.Add(payroll);
            await _context.SaveChangesAsync();
            return payroll;
        }

        public async Task<Payroll> UpdateAsync(Payroll payroll)
        {
            _context.Payrolls.Update(payroll);
            await _context.SaveChangesAsync();
            return payroll;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var payroll = await _context.Payrolls.FindAsync(id);
            if (payroll == null)
            {
                return false;
            }

            _context.Payrolls.Remove(payroll);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<SalaryComponent>> GetSalaryComponentsAsync(int payrollId)
        {
            return await _context.SalaryComponents
                .Where(sc => sc.PayrollId == payrollId)
                .ToListAsync();
        }

        public async Task<SalaryComponent> AddSalaryComponentAsync(SalaryComponent component)
        {
            _context.SalaryComponents.Add(component);
            await _context.SaveChangesAsync();
            return component;
        }

        public async Task<bool> DeleteSalaryComponentAsync(int componentId)
        {
            var component = await _context.SalaryComponents.FindAsync(componentId);
            if (component == null)
            {
                return false;
            }

            _context.SalaryComponents.Remove(component);
            await _context.SaveChangesAsync();
            return true;
        }
    }
} 