namespace OGLH.Domain.Entities;

public class Progress
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int LessonId { get; set; }
    public bool Completed { get; set; }
    public int? Score { get; set; }
    public DateTime Timestamp { get; set; }

    public User? User { get; set; }
    public Lesson? Lesson { get; set; }
}