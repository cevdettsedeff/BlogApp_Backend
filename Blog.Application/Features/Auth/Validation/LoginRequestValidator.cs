using Blog.Application.Features.Auth.Contracts.Login;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(120);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(72);

        RuleFor(x => x.TwoFactorCode)
            .Length(6)
            .When(x => !string.IsNullOrWhiteSpace(x.TwoFactorCode));
    }
}
