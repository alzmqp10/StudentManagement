using System.ComponentModel.DataAnnotations;

namespace StudentsManagement.Models;

public class AuditLog
{
    public int Id { get; set; }
    
    public string? UserId { get; set; } // Liên kết với AspNetUsers (có thể null nếu system)
    public string UserName { get; set; } = string.Empty;

    public string Action { get; set; } = string.Empty; // Create, Update, Delete
    public string TableName { get; set; } = string.Empty;
    public string RecordId { get; set; } = string.Empty;
    
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public string? Details { get; set; }
    public string? IpAddress { get; set; }

    public string? OldValues { get; set; } // JSON string
    public string? NewValues { get; set; } // JSON string
}
