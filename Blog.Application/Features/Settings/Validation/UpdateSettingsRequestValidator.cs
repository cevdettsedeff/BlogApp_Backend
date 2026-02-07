using Blog.Application.Features.Settings.Contracts.UpdateSettings;
using Blog.Application.Validation;
using FluentValidation;

namespace Blog.Application.Features.Settings.Validation;

public sealed class UpdateSettingsRequestValidator : AbstractValidator<UpdateSettingsRequest>
{
    public UpdateSettingsRequestValidator()
    {
        RuleFor(x => x.Language).NotEmpty()
            .Must(Rules.BeValidLanguage).WithMessage("Language sadece 'tr' veya 'en' olabilir.");

        RuleFor(x => x.SiteTitle).NotEmpty().MaximumLength(80);
        RuleFor(x => x.SiteDescription).NotEmpty().MaximumLength(240);

        RuleFor(x => x.ThemeMode)
            .NotEmpty()
            .Must(x => x is "Light" or "Dark" or "Auto")
            .WithMessage("ThemeMode sadece Light, Dark veya Auto olabilir.");

        RuleFor(x => x.NewsletterTitle).NotEmpty().MaximumLength(80);
        RuleFor(x => x.NewsletterDescription).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ViewCountDelayMs).InclusiveBetween(0, 600000);

        RuleFor(x => x.LogoUrl).Must(Rules.BeValidOptionalUrl);
        RuleFor(x => x.FaviconUrl).Must(Rules.BeValidOptionalUrl);
    }
}
