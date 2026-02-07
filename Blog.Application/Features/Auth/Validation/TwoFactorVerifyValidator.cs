using Blog.Application.Features.Auth.Contracts.TwoFactor;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class TwoFactorVerifyValidator : AbstractValidator<TwoFactorVerifyRequest>
{
    public TwoFactorVerifyValidator()
    {
        RuleFor(x => x.Code).NotEmpty().Length(6);
    }
}
