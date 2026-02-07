using Blog.Application.Features.Auth.Contracts.TwoFactor;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class TwoFactorDisableValidator : AbstractValidator<TwoFactorDisableRequest>
{
    public TwoFactorDisableValidator()
    {
        RuleFor(x => x.Code).NotEmpty().Length(6);
    }
}
