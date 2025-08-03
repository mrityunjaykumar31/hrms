using System.ComponentModel.DataAnnotations;

namespace HRMS.API.Models
{
    public class Document
    {
        public int Id { get; set; }
        
        public int EmployeeId { get; set; }
        
        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string FileType { get; set; } = string.Empty;
        
        public long FileSize { get; set; }
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        public string UploadedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        
        // Navigation Properties
        public virtual Employee Employee { get; set; } = null!;
    }
} 