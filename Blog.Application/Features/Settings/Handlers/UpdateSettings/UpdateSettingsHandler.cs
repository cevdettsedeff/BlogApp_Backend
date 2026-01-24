using Blog.Application.Abstractions.Persistence;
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

        s.SiteTitle = request.SiteTitle.Trim();
        s.SiteDescription = request.SiteDescription.Trim();
        s.ThemeMode = request.ThemeMode;
        s.NewsletterEnabled = request.NewsletterEnabled;
        s.NewsletterTitle = request.NewsletterTitle.Trim();
        s.NewsletterDescription = request.NewsletterDescription.Trim();
        s.LogoUrl = request.LogoUrl;
        s.FaviconUrl = request.FaviconUrl;
        s.FeaturedPostId = request.FeaturedPostId;

        await _db.SaveChangesAsync(ct);
        return new UpdateSettingsResponse(true);
    }
}
