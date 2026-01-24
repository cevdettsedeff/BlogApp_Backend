using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Settings.Contracts.GetPublicSettings;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Settings.Handlers.GetPublicSettings;

public sealed class GetPublicSettingsHandler : IGetPublicSettingsHandler
{
    private readonly IAppDbContext _db;
    public GetPublicSettingsHandler(IAppDbContext db) => _db = db;

    public async Task<PublicSettingsDto> Handle(GetPublicSettingsQuery query, CancellationToken ct)
    {
        var s = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(ct);

        if (s is null)
        {
            // default values
            return new PublicSettingsDto(
                "My Blog", "Tech • Travel • Career", "Auto",
                false, "Newsletter", "Stay updated!",
                null, null, null
            );
        }

        return new PublicSettingsDto(
            s.SiteTitle,
            s.SiteDescription,
            s.ThemeMode,
            s.NewsletterEnabled,
            s.NewsletterTitle,
            s.NewsletterDescription,
            s.LogoUrl,
            s.FaviconUrl,
            s.FeaturedPostId
        );
    }
}
