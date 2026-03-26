namespace OGLH.Domain.Entities;

public class Assignment
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public int ClassId { get; set; }
    public int AssignedBy { get; set; }
    public DateTime AssignedAt { get; set; }

    public string? GameConfig { get; set; }

    public Lesson? Lesson { get; set; }
    public Class? Class { get; set; }
    public User? Assigner { get; set; }
}