namespace OGLH.Domain.Entities;

public class Quiz
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string Questions { get; set; } = "[]"; // JSON stored as string; Infrastructure maps to JSONB
    public DateTime CreatedAt { get; set; }

    public Lesson? Lesson { get; set; }
}