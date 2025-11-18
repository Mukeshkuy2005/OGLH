namespace OGLH.Domain.Entities;

public class AuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string Action { get; set; } = null!;
    public string Details { get; set; } = "{}"; // JSON
    public DateTime Timestamp { get; set; }

    public User? User { get; set; }
}