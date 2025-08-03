using System.ComponentModel.DataAnnotations;

namespace HRMS.API.DTOs
{
    public class PayslipRequestDto
    {
        [Required]
        public int PayrollId { get; set; }
        
        public bool IncludeComponents { get; set; } = true;
    }

    public class PayslipResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public PayslipDto? Payslip { get; set; }
        public byte[]? PdfContent { get; set; }
        public string? FileName { get; set; }
    }

    public class PayslipListDto
    {
        public int PayrollId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string PayPeriod { get; set; } = string.Empty;
        public decimal NetPay { get; set; }
        public string GeneratedAt { get; set; } = string.Empty;
        public bool IsPaid { get; set; }
    }

    public class GeneratePayslipDto
    {
        [Required]
        public int PayrollId { get; set; }
        
        public string? CustomMessage { get; set; }
        public bool IncludeCompanyLogo { get; set; } = true;
        public string? Template { get; set; } = "default";
    }
} 