using FluentValidation;
using OGLH.Application.Features.Auth.Commands;

namespace OGLH.Application.Features.Auth.Validators;

public class RegisterUserValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(320);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.Role).NotEmpty().Must(r => new[] { "Student", "Teacher" }.Contains(r)).WithMessage("Role must be Student or Teacher");
    }
}