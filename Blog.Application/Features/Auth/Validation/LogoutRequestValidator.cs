using Blog.Application.Features.Auth.Contracts.Logout;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class LogoutRequestValidator : AbstractValidator<LogoutRequest>
{
    public LogoutRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .MinimumLength(20)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.RefreshToken));
    }
}
