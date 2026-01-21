using StudentsManagement.Data;
using StudentsManagement.Models;

namespace StudentsManagement.Services;

public interface IAuditService
{
    Task LogAsync(string userName, string action, string details, string ipAddress);
}

public class AuditService : IAuditService
{
    private readonly ApplicationDbContext _context;

    public AuditService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(string userName, string action, string details, string ipAddress)
    {
        var log = new AuditLog
        {
            UserName = userName,
            Action = action,
            Details = details,
            IpAddress = ipAddress,
            Timestamp = DateTime.Now
        };
        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}
