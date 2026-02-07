using Blog.Application.Features.Settings.Contracts.GetAdminSettings;
using FluentValidation;

namespace Blog.Application.Features.Settings.Validation
{
    public sealed class GetAdminSettingsQueryValidator : AbstractValidator<GetAdminSettingsQuery>
    {
        public GetAdminSettingsQueryValidator()
        {
            RuleFor(x => x.Language).IsInEnum();
        }
    }
}
