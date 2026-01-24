using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Settings.Contracts.GetAdminSettings;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Settings.Handlers.GetAdminSettings;

public sealed class GetAdminSettingsHandler : IGetAdminSettingsHandler
{
    private readonly IAppDbContext _db;
    public GetAdminSettingsHandler(IAppDbContext db) => _db = db;

    public async Task<AdminSettingsDto> Handle(GetAdminSettingsQuery query, CancellationToken ct)
    {
        var s = await _db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(ct);
        if (s is null)
            throw new InvalidOperationException("Settings not initialized.");

        return new AdminSettingsDto(
            s.Id,
            s.SiteTitle,
            s.SiteDescription,
            s.ThemeMode,
            s.NewsletterEnabled,
            s.NewsletterTitle,
            s.NewsletterDescription,
            s.LogoUrl,
            s.FaviconUrl,
            s.FeaturedPostId,
            s.CreatedAt,
            s.UpdatedAt
        );
    }
}
