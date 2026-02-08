namespace Blog.Application.Features.About.Contracts.GetPublicAbout;

public sealed record PublicAboutContactDto(
    string? Email,
    string? LinkedInUrl,
    string? InstagramUrl,
    string SiteTitle,
    string SiteDescription
);
