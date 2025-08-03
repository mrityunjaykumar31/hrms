using System.ComponentModel.DataAnnotations;

namespace HRMS.API.Models
{
    public enum ComponentType
    {
        Basic = 0,
        HRA = 1,
        Bonus = 2,
        Allowance = 3,
        Deduction = 4,
        Tax = 5,
        Other = 6
    }

    public class SalaryComponent
    {
        public int Id { get; set; }
        
        public int PayrollId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        public decimal Amount { get; set; }
        
        public ComponentType Type { get; set; }
        
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation Properties
        public virtual Payroll Payroll { get; set; } = null!;
    }
} 