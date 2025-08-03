using System.ComponentModel.DataAnnotations;

namespace HRMS.API.Models
{
    public class LeaveType
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(200)]
        public string? Description { get; set; }
        
        public int DefaultDays { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation Properties
        public virtual ICollection<Leave> Leaves { get; set; } = new List<Leave>();
    }
} 