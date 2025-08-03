using HRMS.API.DTOs;
using HRMS.API.Models;
using HRMS.API.Repositories;
using HRMS.API.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace HRMS.API.Services
{
    public class PayrollService : IPayrollService
    {
        private readonly IPayrollRepository _payrollRepository;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;

        public PayrollService(IPayrollRepository payrollRepository, IMapper mapper, ApplicationDbContext context)
        {
            _payrollRepository = payrollRepository;
            _mapper = mapper;
            _context = context;
        }

        public async Task<List<PayrollDto>> GetAllPayrollsAsync()
        {
            var payrolls = await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.SalaryComponents)
                .OrderByDescending(p => p.PayPeriod)
                .ToListAsync();

            return _mapper.Map<List<PayrollDto>>(payrolls);
        }

        public async Task<List<PayrollDto>> GetPayrollsByEmployeeAsync(int employeeId)
        {
            var payrolls = await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.SalaryComponents)
                .Where(p => p.EmployeeId == employeeId)
                .OrderByDescending(p => p.PayPeriod)
                .ToListAsync();

            return _mapper.Map<List<PayrollDto>>(payrolls);
        }

        public async Task<List<PayrollDto>> GetPayrollsByPeriodAsync(DateTime payPeriod)
        {
            var payrolls = await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.SalaryComponents)
                .Where(p => p.PayPeriod.Month == payPeriod.Month && p.PayPeriod.Year == payPeriod.Year)
                .OrderBy(p => p.Employee.FirstName)
                .ToListAsync();

            return _mapper.Map<List<PayrollDto>>(payrolls);
        }

        public async Task<PayrollDto?> GetPayrollByIdAsync(int id)
        {
            var payroll = await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.SalaryComponents)
                .FirstOrDefaultAsync(p => p.Id == id);

            return _mapper.Map<PayrollDto>(payroll);
        }

        public async Task<PayrollDto> CreatePayrollAsync(CreatePayrollDto createPayrollDto, string generatedBy)
        {
            var employee = await _context.Employees.FindAsync(createPayrollDto.EmployeeId);
            if (employee == null)
            {
                throw new Exception("Employee not found");
            }

            var payroll = new Payroll
            {
                EmployeeId = createPayrollDto.EmployeeId,
                PayPeriod = createPayrollDto.PayPeriod,
                BasicSalary = employee.BasicSalary,
                HRA = employee.BasicSalary * 0.4m, // 40% of basic salary
                Bonus = createPayrollDto.Bonus,
                Deductions = employee.BasicSalary * 0.1m, // 10% deductions
                NetPay = employee.BasicSalary + (employee.BasicSalary * 0.4m) + createPayrollDto.Bonus - (employee.BasicSalary * 0.1m),
                WorkingDays = 22, // Default working days
                LeaveDays = 0,
                LeaveWithoutPay = 0,
                TaxAmount = employee.BasicSalary * 0.05m, // 5% tax
                Notes = createPayrollDto.Notes,
                GeneratedAt = DateTime.UtcNow,
                GeneratedBy = generatedBy,
                IsPaid = false
            };

            var createdPayroll = await _payrollRepository.AddAsync(payroll);
            await _context.SaveChangesAsync();

            return await GetPayrollByIdAsync(createdPayroll.Id);
        }

        public async Task<List<PayrollDto>> GeneratePayrollAsync(GeneratePayrollDto generatePayrollDto, string generatedBy)
        {
            var employees = new List<Employee>();
            
            if (generatePayrollDto.GenerateForAllEmployees)
            {
                employees = await _context.Employees.Where(e => e.IsActive).ToListAsync();
            }
            else
            {
                employees = await _context.Employees
                    .Where(e => generatePayrollDto.EmployeeIds.Contains(e.Id) && e.IsActive)
                    .ToListAsync();
            }

            var generatedPayrolls = new List<PayrollDto>();

            foreach (var employee in employees)
            {
                var createPayrollDto = new CreatePayrollDto
                {
                    EmployeeId = employee.Id,
                    PayPeriod = generatePayrollDto.PayPeriod,
                    Bonus = 0,
                    Notes = "Auto-generated payroll"
                };

                var payroll = await CreatePayrollAsync(createPayrollDto, generatedBy);
                generatedPayrolls.Add(payroll);
            }

            return generatedPayrolls;
        }

        public async Task<PayrollDto> UpdatePayrollAsync(int id, CreatePayrollDto updatePayrollDto)
        {
            var payroll = await _context.Payrolls.FindAsync(id);
            if (payroll == null)
            {
                throw new Exception("Payroll not found");
            }

            payroll.Bonus = updatePayrollDto.Bonus;
            payroll.Notes = updatePayrollDto.Notes;
            payroll.NetPay = payroll.BasicSalary + payroll.HRA + payroll.Bonus - payroll.Deductions - payroll.TaxAmount;

            var updatedPayroll = await _payrollRepository.UpdateAsync(payroll);
            await _context.SaveChangesAsync();

            return await GetPayrollByIdAsync(updatedPayroll.Id);
        }

        public async Task<bool> DeletePayrollAsync(int id)
        {
            var result = await _payrollRepository.DeleteAsync(id);
            await _context.SaveChangesAsync();
            return result;
        }

        public async Task<PayrollSummaryDto> GetPayrollSummaryAsync(DateTime payPeriod)
        {
            var payrolls = await GetPayrollsByPeriodAsync(payPeriod);

            return new PayrollSummaryDto
            {
                PayPeriod = payPeriod,
                TotalEmployees = payrolls.Count,
                TotalBasicSalary = payrolls.Sum(p => p.BasicSalary),
                TotalHRA = payrolls.Sum(p => p.HRA),
                TotalBonus = payrolls.Sum(p => p.Bonus),
                TotalDeductions = payrolls.Sum(p => p.Deductions),
                TotalNetPay = payrolls.Sum(p => p.NetPay),
                TotalTaxAmount = payrolls.Sum(p => p.TaxAmount),
                TotalWorkingDays = payrolls.Sum(p => p.WorkingDays),
                TotalLeaveDays = payrolls.Sum(p => p.LeaveDays)
            };
        }

        public async Task<PayslipDto> GetPayslipAsync(int payrollId)
        {
            var payroll = await _context.Payrolls
                .Include(p => p.Employee)
                .Include(p => p.SalaryComponents)
                .FirstOrDefaultAsync(p => p.Id == payrollId);

            if (payroll == null)
            {
                throw new Exception("Payroll not found");
            }

            return new PayslipDto
            {
                PayrollId = payroll.Id,
                EmployeeName = payroll.Employee.FullName,
                EmployeeId = payroll.Employee.Id.ToString(),
                Department = payroll.Employee.Department.Name,
                Position = payroll.Employee.Position,
                PayPeriod = payroll.PayPeriod,
                GeneratedAt = payroll.GeneratedAt,
                BasicSalary = payroll.BasicSalary,
                HRA = payroll.HRA,
                Bonus = payroll.Bonus,
                Deductions = payroll.Deductions,
                NetPay = payroll.NetPay,
                WorkingDays = payroll.WorkingDays,
                LeaveDays = payroll.LeaveDays,
                LeaveWithoutPay = payroll.LeaveWithoutPay,
                TaxAmount = payroll.TaxAmount,
                SalaryComponents = _mapper.Map<List<SalaryComponentDto>>(payroll.SalaryComponents)
            };
        }

        public async Task<byte[]> GeneratePayslipPdfAsync(int payrollId)
        {
            var payslip = await GetPayslipAsync(payrollId);
            
            // Simple HTML to PDF conversion (in a real app, use a proper PDF library)
            var html = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; margin: 20px; }}
                        .header {{ text-align: center; border-bottom: 2px solid #333; padding-bottom: 10px; }}
                        .section {{ margin: 20px 0; }}
                        table {{ width: 100%; border-collapse: collapse; }}
                        th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
                        th {{ background-color: #f2f2f2; }}
                    </style>
                </head>
                <body>
                    <div class='header'>
                        <h1>PAYSLIP</h1>
                        <p>Pay Period: {payslip.PayPeriod:MMMM yyyy}</p>
                    </div>
                    
                    <div class='section'>
                        <h3>Employee Information</h3>
                        <table>
                            <tr><td><strong>Name:</strong></td><td>{payslip.EmployeeName}</td></tr>
                            <tr><td><strong>Employee ID:</strong></td><td>{payslip.EmployeeId}</td></tr>
                            <tr><td><strong>Department:</strong></td><td>{payslip.Department}</td></tr>
                            <tr><td><strong>Position:</strong></td><td>{payslip.Position}</td></tr>
                        </table>
                    </div>
                    
                    <div class='section'>
                        <h3>Salary Details</h3>
                        <table>
                            <tr><th>Component</th><th>Amount</th></tr>
                            <tr><td>Basic Salary</td><td>${payslip.BasicSalary:N2}</td></tr>
                            <tr><td>HRA</td><td>${payslip.HRA:N2}</td></tr>
                            <tr><td>Bonus</td><td>${payslip.Bonus:N2}</td></tr>
                            <tr><td><strong>Gross Pay</strong></td><td><strong>${payslip.BasicSalary + payslip.HRA + payslip.Bonus:N2}</strong></td></tr>
                            <tr><td>Deductions</td><td>-${payslip.Deductions:N2}</td></tr>
                            <tr><td>Tax</td><td>-${payslip.TaxAmount:N2}</td></tr>
                            <tr><td><strong>Net Pay</strong></td><td><strong>${payslip.NetPay:N2}</strong></td></tr>
                        </table>
                    </div>
                    
                    <div class='section'>
                        <p><strong>Generated on:</strong> {payslip.GeneratedAt:dd/MM/yyyy HH:mm}</p>
                    </div>
                </body>
                </html>";

            // Convert HTML to PDF (simplified - in real app use DinkToPdf or similar)
            var bytes = System.Text.Encoding.UTF8.GetBytes(html);
            return bytes;
        }

        public async Task<bool> MarkPayrollAsPaidAsync(int id)
        {
            var payroll = await _context.Payrolls.FindAsync(id);
            if (payroll == null)
            {
                return false;
            }

            payroll.IsPaid = true;
            payroll.PaidAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<SalaryComponentDto>> GetSalaryComponentsAsync(int payrollId)
        {
            var components = await _payrollRepository.GetSalaryComponentsAsync(payrollId);
            return _mapper.Map<List<SalaryComponentDto>>(components);
        }
    }
} 