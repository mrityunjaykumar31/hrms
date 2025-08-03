using System.ComponentModel.DataAnnotations;
using HRMS.API.Models;

namespace HRMS.API.DTOs
{
    public class PayrollDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime PayPeriod { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
        public int WorkingDays { get; set; }
        public int LeaveDays { get; set; }
        public decimal LeaveWithoutPay { get; set; }
        public decimal TaxAmount { get; set; }
        public string? Notes { get; set; }
        public DateTime GeneratedAt { get; set; }
        public string GeneratedBy { get; set; } = string.Empty;
        public bool IsPaid { get; set; }
        public DateTime? PaidAt { get; set; }
        public List<SalaryComponentDto> SalaryComponents { get; set; } = new List<SalaryComponentDto>();
    }

    public class CreatePayrollDto
    {
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public DateTime PayPeriod { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal Bonus { get; set; }
        
        public string? Notes { get; set; }
    }

    public class GeneratePayrollDto
    {
        [Required]
        public DateTime PayPeriod { get; set; }
        
        public List<int> EmployeeIds { get; set; } = new List<int>();
        
        public bool GenerateForAllEmployees { get; set; } = false;
    }

    public class SalaryComponentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public ComponentType Type { get; set; }
        public string? Description { get; set; }
    }

    public class PayrollSummaryDto
    {
        public DateTime PayPeriod { get; set; }
        public int TotalEmployees { get; set; }
        public decimal TotalBasicSalary { get; set; }
        public decimal TotalHRA { get; set; }
        public decimal TotalBonus { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal TotalNetPay { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public int TotalWorkingDays { get; set; }
        public int TotalLeaveDays { get; set; }
    }

    public class PayslipDto
    {
        public int PayrollId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public DateTime PayPeriod { get; set; }
        public DateTime GeneratedAt { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
        public int WorkingDays { get; set; }
        public int LeaveDays { get; set; }
        public decimal LeaveWithoutPay { get; set; }
        public decimal TaxAmount { get; set; }
        public List<SalaryComponentDto> SalaryComponents { get; set; } = new List<SalaryComponentDto>();
    }
} 