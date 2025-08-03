using System.ComponentModel.DataAnnotations;

namespace HRMS.API.Models
{
    public class Payroll
    {
        public int Id { get; set; }
        
        public int EmployeeId { get; set; }
        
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
        
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        
        public string GeneratedBy { get; set; } = string.Empty;
        
        public bool IsPaid { get; set; } = false;
        
        public DateTime? PaidAt { get; set; }
        
        // Navigation Properties
        public virtual Employee Employee { get; set; } = null!;
        public virtual ICollection<SalaryComponent> SalaryComponents { get; set; } = new List<SalaryComponent>();
    }
} 