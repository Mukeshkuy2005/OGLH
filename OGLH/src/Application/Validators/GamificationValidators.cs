using FluentValidation;
using OGLH.Application.DTOs;

namespace OGLH.Application.Validators
{
    public class BadgeValidator : AbstractValidator<BadgeDto>
    {
        public BadgeValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Badge name is required")
                .MaximumLength(50).WithMessage("Badge name cannot exceed 50 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Badge description is required")
                .MaximumLength(200).WithMessage("Badge description cannot exceed 200 characters");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Badge image URL is required")
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .WithMessage("Badge image URL must be a valid URL");

            RuleFor(x => x.Requirements)
                .NotEmpty().WithMessage("Badge requirements cannot be empty");
        }
    }

    public class LeaderboardValidator : AbstractValidator<LeaderboardDto>
    {
        public LeaderboardValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User ID is required");

            RuleFor(x => x.Points)
                .GreaterThanOrEqualTo(0).WithMessage("Points cannot be negative");

            RuleFor(x => x.Level)
                .GreaterThanOrEqualTo(0).WithMessage("Level must be 0 or greater");

            RuleFor(x => x.Rank)
                .GreaterThanOrEqualTo(0).WithMessage("Rank must be 0 or greater");

            When(x => x.LastUpdated.HasValue, () =>
            {
                RuleFor(x => x.LastUpdated)
                    .Must(date => date <= DateTime.UtcNow)
                    .WithMessage("Last updated date cannot be in the future");
            });
        }
    }

    public class BadgeAwardRequestValidator : AbstractValidator<BadgeAwardRequestDto>
    {
        public BadgeAwardRequestValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User ID is required");

            RuleFor(x => x.BadgeId)
                .GreaterThan(0).WithMessage("Badge ID is required");

            RuleFor(x => x.AwardedAt)
                .NotNull().WithMessage("Award date is required")
                .Must(date => date <= DateTime.UtcNow)
                .WithMessage("Award date cannot be in the future");

            RuleFor(x => x.Criteria)
                .NotEmpty().WithMessage("Award criteria is required")
                .MaximumLength(500).WithMessage("Award criteria cannot exceed 500 characters");
        }
    }

    public class PointsUpdateRequestValidator : AbstractValidator<PointsUpdateRequestDto>
    {
        private readonly string[] validActions = new[] { "ADD", "SUBTRACT", "SET" };

        public PointsUpdateRequestValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("User ID is required");

            RuleFor(x => x.Action)
                .NotEmpty().WithMessage("Action is required")
                .Must(action => validActions.Contains(action))
                .WithMessage($"Action must be one of: {string.Join(", ", validActions)}");

            RuleFor(x => x.Points)
                .GreaterThan(0).WithMessage("Points must be greater than 0");

            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Reason is required")
                .MaximumLength(200).WithMessage("Reason cannot exceed 200 characters");
        }
    }
}