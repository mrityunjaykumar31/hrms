using System.ComponentModel.DataAnnotations;

namespace HRMS.API.DTOs
{

    public class AttendanceReportRequestDto
    {
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime EndDate { get; set; }
        
        public int? EmployeeId { get; set; }
        public int? DepartmentId { get; set; }
        public bool IncludeAbsent { get; set; } = true;
        public bool IncludeLate { get; set; } = true;
        public string? Format { get; set; } = "json"; // json, csv, pdf
    }

    public class AttendanceReportResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<AttendanceReportDto>? Reports { get; set; }
        public AttendanceSummaryDto? Summary { get; set; }
        public byte[]? FileContent { get; set; }
        public string? FileName { get; set; }
    }


    public class AttendanceReportByEmployeeDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LateDays { get; set; }
        public int EarlyDepartureDays { get; set; }
        public decimal TotalWorkHours { get; set; }
        public decimal AverageWorkHours { get; set; }
        public decimal AttendancePercentage { get; set; }
        public List<AttendanceReportDto>? DailyRecords { get; set; }
    }

    public class AttendanceReportByDepartmentDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int TotalEmployees { get; set; }
        public int PresentEmployees { get; set; }
        public int AbsentEmployees { get; set; }
        public int LateEmployees { get; set; }
        public decimal AverageAttendancePercentage { get; set; }
        public decimal TotalWorkHours { get; set; }
        public decimal AverageWorkHours { get; set; }
    }

    public class AttendanceReportFilterDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? EmployeeId { get; set; }
        public int? DepartmentId { get; set; }
        public string? Status { get; set; } // present, absent, late, early
        public bool? IsPresent { get; set; }
        public bool? IsLate { get; set; }
        public string? SortBy { get; set; } = "Date";
        public string? SortOrder { get; set; } = "desc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class AttendanceExportDto
    {
        public string Format { get; set; } = "csv"; // csv, pdf, excel
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? EmployeeId { get; set; }
        public int? DepartmentId { get; set; }
        public bool IncludeSummary { get; set; } = true;
        public bool IncludeDetails { get; set; } = true;
        public string? CustomHeaders { get; set; }
    }

    public class AttendanceStatisticsDto
    {
        public string Period { get; set; } = string.Empty; // daily, weekly, monthly
        public DateTime Date { get; set; }
        public int TotalEmployees { get; set; }
        public int PresentEmployees { get; set; }
        public int AbsentEmployees { get; set; }
        public int LateEmployees { get; set; }
        public decimal AttendancePercentage { get; set; }
        public decimal AverageWorkHours { get; set; }
        public decimal TotalWorkHours { get; set; }
    }
} 