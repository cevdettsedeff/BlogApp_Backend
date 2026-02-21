using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Localization;
using Blog.Application.Features.Settings.Contracts.GetAdminSettings;
using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Settings.Handlers.GetAdminSettings;

public sealed class GetAdminSettingsHandler : IGetAdminSettingsHandler
{
    private readonly IAppDbContext _db;
    public GetAdminSettingsHandler(IAppDbContext db) => _db = db;

    public async Task<AdminSettingsDto> Handle(GetAdminSettingsQuery query, CancellationToken ct)
    {
        var s = await _db.SiteSettings
            .AsNoTracking()
            .Include(x => x.Translations)
            .FirstOrDefaultAsync(ct);
        if (s is null)
            throw new Blog.Application.Common.Exceptions.ApiException(500, Blog.Application.Common.Exceptions.ErrorCodes.SettingsNotInitialized, "Settings not initialized.");

        var language = query.Language;
        var translation = PickTranslation(s.Translations, language);

        return new AdminSettingsDto(
            s.Id,
            SupportedLanguages.ToCode(language),
            translation?.SiteTitle ?? DefaultTitle(language),
            translation?.SiteDescription ?? DefaultDescription(language),
            s.ThemeMode,
            s.NewsletterEnabled,
            translation?.NewsletterTitle ?? DefaultNewsletterTitle(language),
            translation?.NewsletterDescription ?? DefaultNewsletterDescription(language),
            s.LogoUrl,
            s.FaviconUrl,
            s.FeaturedPostId,
            s.ViewCountDelayMs,
            s.CreatedAt,
            s.UpdatedAt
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
