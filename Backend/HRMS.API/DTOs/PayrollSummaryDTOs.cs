using System.ComponentModel.DataAnnotations;

namespace HRMS.API.DTOs
{

    public class PayrollSummaryRequestDto
    {
        [Required]
        public string PayPeriod { get; set; } = string.Empty;
        
        public int? DepartmentId { get; set; }
        public bool IncludeDetails { get; set; } = false;
    }

    public class PayrollSummaryResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public PayrollSummaryDto? Summary { get; set; }
        public List<PayrollDto>? PayrollDetails { get; set; }
    }

    public class PayrollSummaryListDto
    {
        public string PayPeriod { get; set; } = string.Empty;
        public int TotalEmployees { get; set; }
        public decimal TotalNetPay { get; set; }
        public int PaidEmployees { get; set; }
        public int PendingEmployees { get; set; }
        public string GeneratedAt { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class PayrollSummaryByDepartmentDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
        public decimal TotalBasicSalary { get; set; }
        public decimal TotalHRA { get; set; }
        public decimal TotalBonus { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal TotalNetPay { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public decimal AverageSalary { get; set; }
    }

    public class PayrollSummaryByMonthDto
    {
        public string Month { get; set; } = string.Empty;
        public int Year { get; set; }
        public int TotalEmployees { get; set; }
        public decimal TotalNetPay { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public int TotalWorkingDays { get; set; }
        public int TotalLeaveDays { get; set; }
        public decimal AverageSalary { get; set; }
    }

    public class PayrollSummaryFilterDto
    {
        public string? PayPeriod { get; set; }
        public int? DepartmentId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsPaid { get; set; }
        public string? SortBy { get; set; } = "PayPeriod";
        public string? SortOrder { get; set; } = "desc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
} 