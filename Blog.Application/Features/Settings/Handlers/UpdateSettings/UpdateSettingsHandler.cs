using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Localization;
using Blog.Application.Features.Settings.Contracts.UpdateSettings;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Settings.Handlers.UpdateSettings;

public sealed class UpdateSettingsHandler : IUpdateSettingsHandler
{
    private readonly IAppDbContext _db;
    public UpdateSettingsHandler(IAppDbContext db) => _db = db;

    public async Task<UpdateSettingsResponse> Handle(UpdateSettingsRequest request, CancellationToken ct)
    {
        var s = await _db.SiteSettings.FirstOrDefaultAsync(ct);

        if (s is null)
        {
            s = new SiteSettings();
            _db.SiteSettings.Add(s);
        }

        var language = SupportedLanguages.ParseOrDefault(request.Language);

        s.ThemeMode = request.ThemeMode;
        s.NewsletterEnabled = request.NewsletterEnabled;
        s.LogoUrl = request.LogoUrl;
        s.FaviconUrl = request.FaviconUrl;
        s.FeaturedPostId = request.FeaturedPostId;
        s.ViewCountDelayMs = request.ViewCountDelayMs;

        var translation = await _db.SiteSettingsTranslations
            .FirstOrDefaultAsync(x => x.SiteSettingsId == s.Id && x.Language == language, ct);
        if (translation is null)
        {
            translation = new SiteSettingsTranslation
            {
                SiteSettings = s,
                Language = language
            };
            _db.SiteSettingsTranslations.Add(translation);
        }

        translation.SiteTitle = request.SiteTitle.Trim();
        translation.SiteDescription = request.SiteDescription.Trim();
        translation.NewsletterTitle = request.NewsletterTitle.Trim();
        translation.NewsletterDescription = request.NewsletterDescription.Trim();

        await _db.SaveChangesAsync(ct);
        return new UpdateSettingsResponse(true);
    }
}
