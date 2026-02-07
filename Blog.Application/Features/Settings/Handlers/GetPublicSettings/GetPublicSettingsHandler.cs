using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Localization;
using Blog.Application.Features.Settings.Contracts.GetPublicSettings;
using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Settings.Handlers.GetPublicSettings;

public sealed class GetPublicSettingsHandler : IGetPublicSettingsHandler
{
    private readonly IAppDbContext _db;
    public GetPublicSettingsHandler(IAppDbContext db) => _db = db;

    public async Task<PublicSettingsDto> Handle(GetPublicSettingsQuery query, CancellationToken ct)
    {
        var language = query.Language;
        var s = await _db.SiteSettings
            .AsNoTracking()
            .Include(x => x.Translations)
            .FirstOrDefaultAsync(ct);

        if (s is null)
        {
            return new PublicSettingsDto(
                DefaultTitle(language),
                DefaultDescription(language),
                "Auto",
                false,
                DefaultNewsletterTitle(language),
                DefaultNewsletterDescription(language),
                null,
                null,
                null,
                10000
            );
        }

        var translation = PickTranslation(s.Translations, language);

        return new PublicSettingsDto(
            translation?.SiteTitle ?? DefaultTitle(language),
            translation?.SiteDescription ?? DefaultDescription(language),
            s.ThemeMode,
            s.NewsletterEnabled,
            translation?.NewsletterTitle ?? DefaultNewsletterTitle(language),
            translation?.NewsletterDescription ?? DefaultNewsletterDescription(language),
            s.LogoUrl,
            s.FaviconUrl,
            s.FeaturedPostId,
            s.ViewCountDelayMs
        );
    }

    private static SiteSettingsTranslation? PickTranslation(
        IEnumerable<SiteSettingsTranslation> translations,
        LanguageCode language)
        => translations.FirstOrDefault(t => t.Language == language)
           ?? translations.FirstOrDefault(t => t.Language == SupportedLanguages.Default);

    private static string DefaultTitle(LanguageCode language)
        => language == LanguageCode.En ? "My Blog" : "Bilgi Blogu";

    private static string DefaultDescription(LanguageCode language)
        => language == LanguageCode.En
            ? "Tech, travel and career posts"
            : "Teknoloji, gezi ve kariyer üzerine paylaşımlar";

    private static string DefaultNewsletterTitle(LanguageCode language)
        => language == LanguageCode.En ? "Newsletter" : "Yeni yazılardan haberdar ol";

    private static string DefaultNewsletterDescription(LanguageCode language)
        => language == LanguageCode.En ? "Weekly email, no spam" : "Haftada bir e-posta, spam yok";
}
