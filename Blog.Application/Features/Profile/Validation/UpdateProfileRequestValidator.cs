using Blog.Application.Features.Profile.Contracts.UpdateProfile;
using Blog.Application.Validation;
using FluentValidation;

namespace Blog.Application.Features.Profile.Validation;

public sealed class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(120);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(120);

        RuleFor(x => x.AvatarUrl)
            .Must(Rules.BeValidOptionalUrl);
    }
}
