using Blog.Application.Features.Auth.Contracts.PasswordReset;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class RequestPasswordResetValidator : AbstractValidator<RequestPasswordResetRequest>
{
    public RequestPasswordResetValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(120);
    }
}
