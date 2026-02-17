using Blog.Application.Features.SupportRequests.Contracts.CreateSupportRequest;
using FluentValidation;

namespace Blog.Application.Features.SupportRequests.Validation;

public sealed class CreateSupportRequestRequestValidator : AbstractValidator<CreateSupportRequestRequest>
{
    public CreateSupportRequestRequestValidator()
    {
        RuleFor(x => x.Subject)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(160);

        RuleFor(x => x.Content)
            .NotEmpty()
            .MinimumLength(10)
            .MaximumLength(4000);
    }
}

