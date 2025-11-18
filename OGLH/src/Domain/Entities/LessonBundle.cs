namespace OGLH.Domain.Entities;

public class LessonBundle
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    // We store list of lesson ids for quick grouping; consider a join table if you need more metadata
    public int[] LessonIds { get; set; } = Array.Empty<int>();
    public string? FilePath { get; set; }
    public DateTime CreatedAt { get; set; }
}