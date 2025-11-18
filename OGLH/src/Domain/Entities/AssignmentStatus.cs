namespace OGLH.Domain.Entities;

public class AssignmentStatus
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }
    public string Status { get; set; } = null!; // Assigned, InProgress, Completed
    public int? Score { get; set; }
    public DateTime? CompletedAt { get; set; }

    public Assignment? Assignment { get; set; }
    public User? Student { get; set; }
}