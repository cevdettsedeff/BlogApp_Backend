using Blog.Application.Features.Auth.Contracts.GoogleLogin;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class GoogleLoginRequestValidator : AbstractValidator<GoogleLoginRequest>
{
    public GoogleLoginRequestValidator()
    {
        RuleFor(x => x.Credential)
            .NotEmpty()
            .MinimumLength(50); // Google id_token genelde uzun

        RuleFor(x => x.TwoFactorCode)
            .Length(6)
            .When(x => !string.IsNullOrWhiteSpace(x.TwoFactorCode));
    }
}
