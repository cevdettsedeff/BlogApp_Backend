using Blog.Application.Features.Auth.Contracts.RefreshToken;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .MinimumLength(20)
            .MaximumLength(500)
            .When(x => !string.IsNullOrWhiteSpace(x.RefreshToken));
    }
}
