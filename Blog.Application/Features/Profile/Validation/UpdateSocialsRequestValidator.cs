using Blog.Application.Features.Profile.Contracts.UpdateSocials;
using Blog.Application.Validation;
using FluentValidation;

namespace Blog.Application.Features.Profile.Validation;

public sealed class UpdateSocialsRequestValidator : AbstractValidator<UpdateSocialsRequest>
{
    public UpdateSocialsRequestValidator()
    {
        RuleFor(x => x.LinkedInUrl).Must(Rules.BeValidOptionalUrl);
        RuleFor(x => x.InstagramUrl).Must(Rules.BeValidOptionalUrl);
    }
}
