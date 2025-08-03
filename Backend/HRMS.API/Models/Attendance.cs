using System.ComponentModel.DataAnnotations;

namespace HRMS.API.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        
        public int EmployeeId { get; set; }
        
        public DateTime ClockInTime { get; set; }
        
        public DateTime? ClockOutTime { get; set; }
        
        public TimeSpan? TotalHours { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public DateTime Date { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation Properties
        public virtual Employee Employee { get; set; } = null!;
        
        // Computed Properties
        public bool IsClockedOut => ClockOutTime.HasValue;
        public TimeSpan WorkedHours => ClockOutTime.HasValue ? ClockOutTime.Value - ClockInTime : TimeSpan.Zero;
    }
} 