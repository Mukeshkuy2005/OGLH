using FluentValidation;
using OGLH.Domain.Entities;

namespace OGLH.Application.Validators
{
    public class ClassValidator : AbstractValidator<Class>
    {
        public ClassValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Class name is required")
                .MaximumLength(100).WithMessage("Class name cannot exceed 100 characters");

            RuleFor(x => x.Grade)
                .NotEmpty().WithMessage("Grade is required")
                .InclusiveBetween(1, 12).WithMessage("Grade must be between 1 and 12");

            RuleFor(x => x.Subject)
                .NotEmpty().WithMessage("Subject is required")
                .MaximumLength(50).WithMessage("Subject cannot exceed 50 characters");
        }
    }

    public class JoinClassRequestValidator : AbstractValidator<JoinClassRequest>
    {
        public JoinClassRequestValidator()
        {
            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("Student ID is required");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Join code is required")
                .Length(6).WithMessage("Join code must be 6 characters")
                .Matches("^[A-Z0-9]+$").WithMessage("Join code can only contain uppercase letters and numbers");
        }
    }

    public class ClassJoinCodeValidator : AbstractValidator<ClassJoinCode>
    {
        public ClassJoinCodeValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Code is required")
                .Length(6).WithMessage("Code must be 6 characters")
                .Matches("^[A-Z0-9]+$").WithMessage("Code can only contain uppercase letters and numbers");

            RuleFor(x => x.ExpiresAt)
                .NotEmpty().WithMessage("Expiration date is required")
                .Must(date => date > DateTime.UtcNow)
                .WithMessage("Expiration date must be in the future");
        }
    }
}

public class JoinClassRequest
{
    public int StudentId { get; set; }
    public string Code { get; set; } = null!;
}