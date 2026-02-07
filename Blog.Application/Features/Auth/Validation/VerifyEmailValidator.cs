using Blog.Application.Features.Auth.Contracts.EmailVerification;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class VerifyEmailValidator : AbstractValidator<VerifyEmailRequest>
{
    public VerifyEmailValidator()
    {
        RuleFor(x => x.Token).NotEmpty().MinimumLength(20).MaximumLength(500);
    }
}
