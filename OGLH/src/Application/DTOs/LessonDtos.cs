namespace OGLH.Application.DTOs
{
    public class LessonFilters
    {
        public int? Grade { get; set; }
        public string? Subject { get; set; }
        public string? Language { get; set; }
    }

    public class CreateLessonRequest
    {
        public string Title { get; set; } = null!;
        public int Grade { get; set; }
        public string Subject { get; set; } = null!;
        public string Language { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public int CreatedBy { get; set; }
    }

    public class AssignLessonRequest
    {
        public int ClassId { get; set; }
        public int AssignedBy { get; set; }
    }
}