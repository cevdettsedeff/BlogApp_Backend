namespace Blog.Application.Features.Settings.Contracts.GetAdminSettings
{
    public sealed record AdminSettingsDto(
        Guid Id,
        string Language,
        string SiteTitle,
        string SiteDescription,
        string ThemeMode,
        bool NewsletterEnabled,
        string NewsletterTitle,
        string NewsletterDescription,
        string? LogoUrl,
        string? FaviconUrl,
        Guid? FeaturedPostId,
        int ViewCountDelayMs,
        DateTimeOffset CreatedAt,
        DateTimeOffset? UpdatedAt
    );
}
