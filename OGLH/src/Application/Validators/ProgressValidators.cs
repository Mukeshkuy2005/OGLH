using FluentValidation;
using OGLH.Domain.Entities;
using OGLH.Application.DTOs;

namespace OGLH.Application.Validators
{
    public class SyncProgressRequestValidator : AbstractValidator<SyncProgressRequest>
    {
        public SyncProgressRequestValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required");

            RuleFor(x => x.Events)
                .NotNull().WithMessage("Events cannot be null");

            RuleForEach(x => x.Events).SetValidator(new OfflineEventRequestValidator());
        }
    }

    public class OfflineEventRequestValidator : AbstractValidator<OfflineEventRequest>
    {
        private readonly string[] allowedEventTypes = new[]
        {
            "LESSON_STARTED",
            "LESSON_COMPLETED",
            "QUIZ_STARTED",
            "QUIZ_COMPLETED",
            "QUESTION_ANSWERED",
            "ASSIGNMENT_SUBMITTED"
        };

        public OfflineEventRequestValidator()
        {
            RuleFor(x => x.EventType)
                .NotEmpty().WithMessage("Event type is required")
                .Must(type => allowedEventTypes.Contains(type))
                .WithMessage($"Event type must be one of: {string.Join(", ", allowedEventTypes)}");

            RuleFor(x => x.Payload)
                .NotEmpty().WithMessage("Event payload is required")
                .Must(BeValidJson).WithMessage("Payload must be valid JSON");
        }

        private bool BeValidJson(string payload)
        {
            try
            {
                System.Text.Json.JsonDocument.Parse(payload);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    public class AssignmentStatusValidator : AbstractValidator<AssignmentStatus>
    {
        private readonly string[] validStatuses = new[]
        {
            "NOT_STARTED",
            "IN_PROGRESS",
            "COMPLETED",
            "OVERDUE"
        };

        public AssignmentStatusValidator()
        {
            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("Student ID is required");

            RuleFor(x => x.AssignmentId)
                .NotEmpty().WithMessage("Assignment ID is required");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Status is required")
                .Must(status => validStatuses.Contains(status.ToString()))
                .WithMessage($"Status must be one of: {string.Join(", ", validStatuses)}");

            When(x => x.Score.HasValue, () =>
            {
                RuleFor(x => x.Score)
                    .InclusiveBetween(0, 100)
                    .WithMessage("Score must be between 0 and 100");
            });

            When(x => x.CompletedAt.HasValue, () =>
            {
                RuleFor(x => x.CompletedAt)
                    .Must(date => date <= DateTime.UtcNow)
                    .WithMessage("Completion date cannot be in the future");
            });
        }
    }
}