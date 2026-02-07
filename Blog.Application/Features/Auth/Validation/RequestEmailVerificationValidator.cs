using Blog.Application.Features.Auth.Contracts.EmailVerification;
using FluentValidation;

namespace Blog.Application.Features.Auth.Validation;

public sealed class RequestEmailVerificationValidator : AbstractValidator<RequestEmailVerificationRequest>
{
    public RequestEmailVerificationValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(120);
    }
}
