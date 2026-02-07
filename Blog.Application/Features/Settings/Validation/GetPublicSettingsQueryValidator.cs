using Blog.Application.Features.Settings.Contracts.GetPublicSettings;
using FluentValidation;

namespace Blog.Application.Features.Settings.Validation
{
    public sealed class GetPublicSettingsQueryValidator : AbstractValidator<GetPublicSettingsQuery>
    {
        public GetPublicSettingsQueryValidator()
        {
            RuleFor(x => x.Language).IsInEnum();
        }
    }
}
