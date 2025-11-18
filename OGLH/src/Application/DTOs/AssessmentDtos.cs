namespace OGLH.Application.DTOs
{
    public class CreateQuizRequest
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public List<CreateQuizQuestion> Questions { get; set; } = new();
        public int? TimeLimit { get; set; }
        public int? PassingScore { get; set; }
    }

    public class CreateQuizQuestion
    {
        public string Text { get; set; } = null!;
        public List<string> Options { get; set; } = new();
        public int CorrectOptionIndex { get; set; }
    }

    public class CreateAssignmentRequest
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime DueDate { get; set; }
        public int Points { get; set; }
        public int? MinimumPassingScore { get; set; }
    }

    public class QuizSubmissionRequest
    {
        public Guid QuizId { get; set; }
        public Guid UserId { get; set; }
        public List<QuizAnswer> Answers { get; set; } = new();
        public int TimeSpent { get; set; }
    }

    public class QuizAnswer
    {
        public Guid QuestionId { get; set; }
        public List<string> SelectedOptions { get; set; } = new();
    }

    public class AssignmentSubmissionRequest
    {
        public Guid AssignmentId { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; } = null!;
        public List<string> AttachmentUrls { get; set; } = new();
    }
}
