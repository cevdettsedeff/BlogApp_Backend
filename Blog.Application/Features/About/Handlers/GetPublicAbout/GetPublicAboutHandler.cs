using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.About.Contracts.GetPublicAbout;
using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.About.Handlers.GetPublicAbout;

public sealed class GetPublicAboutHandler : IGetPublicAboutHandler
{
    private readonly IAppDbContext _db;

    public GetPublicAboutHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<PublicAboutDto> Handle(GetPublicAboutQuery query, CancellationToken ct)
    {
        var authors = await _db.AuthorProfiles
            .AsNoTracking()
            .OrderByDescending(a => a.Posts.Count(p => p.Status == PostStatus.Published))
            .ThenBy(a => a.DisplayName)
            .Select(a => new PublicAboutMemberDto(
                a.Id,
                a.DisplayName,
                UserRole.Author.ToString(),
                a.Bio,
                a.AvatarUrl,
                a.User.Email,
                a.LinkedInUrl ?? a.User.LinkedInUrl,
                a.InstagramUrl ?? a.User.InstagramUrl,
                a.Posts.Count(p => p.Status == PostStatus.Published)
            ))
            .ToListAsync(ct);

        var adminUsers = await _db.Users
            .AsNoTracking()
            .Where(u => u.Role == UserRole.Admin)
            .OrderBy(u => u.DisplayName)
            .Select(u => new
            {
                u.Id,
                u.DisplayName,
                u.Email,
                u.LinkedInUrl,
                u.InstagramUrl,
                Author = _db.AuthorProfiles
                    .Where(a => a.UserId == u.Id)
                    .Select(a => new
                    {
                        a.Bio,
                        a.AvatarUrl,
                        PublishedPostCount = a.Posts.Count(p => p.Status == PostStatus.Published)
                    })
                    .FirstOrDefault()
            })
            .ToListAsync(ct);

        var admins = adminUsers
            .Select(u => new PublicAboutMemberDto(
                u.Id,
                u.DisplayName,
                UserRole.Admin.ToString(),
                u.Author?.Bio,
                u.Author?.AvatarUrl,
                u.Email,
                u.LinkedInUrl,
                u.InstagramUrl,
                u.Author?.PublishedPostCount ?? 0
            ))
            .ToList();

        var settings = await _db.SiteSettings
            .AsNoTracking()
            .Include(s => s.Translations)
            .FirstOrDefaultAsync(ct);

        var settingsTranslation = PickTranslation(settings?.Translations, query.Language);

        var siteTitle = settingsTranslation?.SiteTitle ?? (query.Language == LanguageCode.En ? "Blog" : "Blog");
        var siteDescription = settingsTranslation?.SiteDescription
            ?? (query.Language == LanguageCode.En
                ? "Technology, travel, and career content"
                : "Teknoloji, gezi ve kariyer içerikleri");

        var primaryContact = admins.FirstOrDefault();

        return new PublicAboutDto(
            query.Language == LanguageCode.En ? "About Us" : "Hakkımızda",
            query.Language == LanguageCode.En
                ? "Meet our editorial team and administrators."
                : "Editör ekibimiz ve yöneticilerimizle tanışın.",
            authors,
            admins,
            new PublicAboutContactDto(
                primaryContact?.Email,
                primaryContact?.LinkedInUrl,
                primaryContact?.InstagramUrl,
                siteTitle,
                siteDescription
            )
        );
    }

    private static SiteSettingsTranslation? PickTranslation(
        IEnumerable<SiteSettingsTranslation>? translations,
        LanguageCode language)
    {
        if (translations is null) return null;
        return translations.FirstOrDefault(t => t.Language == language)
               ?? translations.FirstOrDefault(t => t.Language == LanguageCode.Tr)
               ?? translations.FirstOrDefault();
    }
}
