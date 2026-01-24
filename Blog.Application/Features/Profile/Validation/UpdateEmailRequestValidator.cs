using Blog.Application.Features.Profile.Contracts.UpdateEmail;
using FluentValidation;

namespace Blog.Application.Features.Profile.Validation;

public sealed class UpdateEmailRequestValidator : AbstractValidator<UpdateEmailRequest>
{
    public UpdateEmailRequestValidator()
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(120);

        //TODO: email için özel bir rule tanımla. *csedef
    }
}
