namespace OGLH.Domain.Entities;

public class Lesson
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int Grade { get; set; }
    public string Subject { get; set; } = null!;
    public string Language { get; set; } = null!;
    public string? Description { get; set; }
    public string? FilePath { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public User? Creator { get; set; }
    public ICollection<Quiz>? Quizzes { get; set; }
    public ICollection<Assignment>? Assignments { get; set; }
}
