using FluentValidation;
using OGLH.Application.Features.Auth.Commands;

namespace OGLH.Application.Features.Auth.Validators;

public class LoginUserValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}