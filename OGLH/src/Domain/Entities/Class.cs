namespace OGLH.Domain.Entities;

public class Class
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Grade { get; set; }
    public string Subject { get; set; } = null!;
    public string? Section { get; set; }        // e.g. "A", "B", "C"
    public string? Description { get; set; }    // optional class description
    public bool IsActive { get; set; } = true;  // soft-delete / archive support
    public int TeacherId { get; set; }
    public int SchoolId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public User? Teacher { get; set; }
    public School? School { get; set; }
    public ICollection<Enrollment>? Enrollments { get; set; }
    public ICollection<Assignment>? Assignments { get; set; }
    public ICollection<Leaderboard>? LeaderboardEntries { get; set; }
}