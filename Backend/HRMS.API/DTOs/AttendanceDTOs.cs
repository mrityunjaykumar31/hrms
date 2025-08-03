using System.ComponentModel.DataAnnotations;

namespace HRMS.API.DTOs
{
    public class AttendanceDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime ClockInTime { get; set; }
        public DateTime? ClockOutTime { get; set; }
        public TimeSpan? TotalHours { get; set; }
        public string? Notes { get; set; }
        public DateTime Date { get; set; }
        public bool IsClockedOut { get; set; }
        public TimeSpan WorkedHours { get; set; }
    }

    public class ClockInDto
    {
        [MaxLength(500)]
        public string? Notes { get; set; }
    }

    public class ClockOutDto
    {
        [MaxLength(500)]
        public string? Notes { get; set; }
    }

    public class AttendanceReportDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public DateTime? ClockInTime { get; set; }
        public DateTime? ClockOutTime { get; set; }
        public TimeSpan? TotalHours { get; set; }
        public bool IsPresent { get; set; }
        public bool IsLate { get; set; }
        public bool IsEarlyDeparture { get; set; }
    }

    public class AttendanceSummaryDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LateDays { get; set; }
        public TimeSpan TotalWorkHours { get; set; }
        public TimeSpan AverageWorkHours { get; set; }
    }
} 