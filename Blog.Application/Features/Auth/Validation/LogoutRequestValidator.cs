using Blog.Application.Features.Auth.Contracts.Logout;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class LogoutRequestValidator : AbstractValidator<LogoutRequest>
{
    public LogoutRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .MinimumLength(20)
            .MaximumLength(500);
    }
}
