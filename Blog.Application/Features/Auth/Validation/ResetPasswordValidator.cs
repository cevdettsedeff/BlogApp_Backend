using Blog.Application.Features.Auth.Contracts.PasswordReset;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class ResetPasswordValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Token).NotEmpty().MinimumLength(20).MaximumLength(500);
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6).MaximumLength(100);
    }
}
