namespace OGLH.Domain.Entities;

public class OfflineEvent
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string EventType { get; set; } = null!;
    public string Payload { get; set; } = "{}"; // Store JSON as string; map to JSONB in PostgreSQL
    public bool Synced { get; set; }
    public DateTime CreatedAt { get; set; }

    public User? User { get; set; }
}