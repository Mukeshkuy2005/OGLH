using FluentValidation;
using OGLH.Application.DTOs;

namespace OGLH.Application.Validators
{
    public class CreateLessonRequestValidator : AbstractValidator<CreateLessonRequest>
    {
        public CreateLessonRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MinimumLength(3).WithMessage("Title must be at least 3 characters")
                .MaximumLength(100).WithMessage("Title cannot exceed 100 characters");

            RuleFor(x => x.Grade)
                .NotEmpty().WithMessage("Grade is required")
                .InclusiveBetween(1, 12).WithMessage("Grade must be between 1 and 12");

            RuleFor(x => x.Subject)
                .NotEmpty().WithMessage("Subject is required")
                .MaximumLength(50).WithMessage("Subject cannot exceed 50 characters");

            RuleFor(x => x.Language)
                .NotEmpty().WithMessage("Language is required")
                .MaximumLength(10).WithMessage("Language code cannot exceed 10 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

            RuleFor(x => x.FilePath)
                .NotEmpty().WithMessage("File path is required")
                .MaximumLength(500).WithMessage("File path cannot exceed 500 characters")
                .Must(path => path.StartsWith("/content/"))
                .WithMessage("File path must start with /content/");

            RuleFor(x => x.CreatedBy)
                .NotEmpty().WithMessage("Creator ID is required");
        }
    }

    public class LessonFiltersValidator : AbstractValidator<LessonFilters>
    {
        public LessonFiltersValidator()
        {
            When(x => x.Grade.HasValue, () =>
            {
                RuleFor(x => x.Grade)
                    .InclusiveBetween(1, 12)
                    .WithMessage("Grade must be between 1 and 12");
            });

            When(x => !string.IsNullOrEmpty(x.Subject), () =>
            {
                RuleFor(x => x.Subject)
                    .MaximumLength(50)
                    .WithMessage("Subject cannot exceed 50 characters");
            });

            When(x => !string.IsNullOrEmpty(x.Language), () =>
            {
                RuleFor(x => x.Language)
                    .MaximumLength(10)
                    .WithMessage("Language code cannot exceed 10 characters");
            });
        }
    }

    public class AssignLessonRequestValidator : AbstractValidator<AssignLessonRequest>
    {
        public AssignLessonRequestValidator()
        {
            RuleFor(x => x.ClassId)
                .NotEmpty().WithMessage("Class ID is required");

            RuleFor(x => x.AssignedBy)
                .NotEmpty().WithMessage("Assigner ID is required");
        }
    }
}