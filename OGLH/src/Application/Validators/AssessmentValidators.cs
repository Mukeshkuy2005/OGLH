using FluentValidation;
using OGLH.Application.DTOs;

namespace OGLH.Application.Validators
{
    public class QuizValidator : AbstractValidator<CreateQuizRequest>
    {
        public QuizValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Quiz title is required")
                .MaximumLength(100).WithMessage("Quiz title cannot exceed 100 characters");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Quiz description cannot exceed 500 characters");

            RuleFor(x => x.Questions)
                .NotEmpty().WithMessage("Quiz must have at least one question");

            RuleFor(x => x.TimeLimit)
                .GreaterThan(0).When(x => x.TimeLimit.HasValue)
                .WithMessage("Time limit must be greater than 0 minutes");

            RuleFor(x => x.PassingScore)
                .InclusiveBetween(0, 100).When(x => x.PassingScore.HasValue)
                .WithMessage("Passing score must be between 0 and 100");
        }
    }

    public class AssignmentValidator : AbstractValidator<CreateAssignmentRequest>
    {
        public AssignmentValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Assignment title is required")
                .MaximumLength(100).WithMessage("Assignment title cannot exceed 100 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Assignment description is required")
                .MaximumLength(1000).WithMessage("Assignment description cannot exceed 1000 characters");

            RuleFor(x => x.DueDate)
                .NotNull().WithMessage("Due date is required")
                .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future");

            RuleFor(x => x.Points)
                .GreaterThan(0).WithMessage("Points must be greater than 0");

            When(x => x.MinimumPassingScore.HasValue, () =>
            {
                RuleFor(x => x.MinimumPassingScore)
                    .InclusiveBetween(0, 100)
                    .WithMessage("Minimum passing score must be between 0 and 100");
            });
        }
    }

    public class QuizSubmissionRequestValidator : AbstractValidator<QuizSubmissionRequest>
    {
        public QuizSubmissionRequestValidator()
        {
            RuleFor(x => x.QuizId)
                .NotEmpty().WithMessage("Quiz ID is required");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required");

            RuleFor(x => x.Answers)
                .NotEmpty().WithMessage("At least one answer is required");

            RuleForEach(x => x.Answers).SetValidator(new QuizAnswerValidator());

            RuleFor(x => x.TimeSpent)
                .GreaterThanOrEqualTo(0).WithMessage("Time spent cannot be negative");
        }
    }

    public class QuizAnswerValidator : AbstractValidator<QuizAnswer>
    {
        public QuizAnswerValidator()
        {
            RuleFor(x => x.QuestionId)
                .NotEmpty().WithMessage("Question ID is required");

            RuleFor(x => x.SelectedOptions)
                .NotEmpty().WithMessage("At least one answer option must be selected");
        }
    }

    public class AssignmentSubmissionRequestValidator : AbstractValidator<AssignmentSubmissionRequest>
    {
        public AssignmentSubmissionRequestValidator()
        {
            RuleFor(x => x.AssignmentId)
                .NotEmpty().WithMessage("Assignment ID is required");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Submission content is required");

            RuleFor(x => x.AttachmentUrls)
                .ForEach(url => url.Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                    .WithMessage("All attachment URLs must be valid URLs"));
        }
    }

    public record QuizSubmissionRequest(Guid QuizId, Guid UserId, List<QuizAnswer> Answers, int TimeSpent);
    public record QuizAnswer(Guid QuestionId, List<string> SelectedOptions);
    public record AssignmentSubmissionRequest(Guid AssignmentId, Guid UserId, string Content, List<string> AttachmentUrls);
}