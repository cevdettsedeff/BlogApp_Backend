namespace Blog.Application.Features.Settings.Contracts.GetPublicSettings
{
    public sealed record PublicSettingsDto(
        string SiteTitle,
        string SiteDescription,
        string ThemeMode,
        bool NewsletterEnabled,
        string NewsletterTitle,
        string NewsletterDescription,
        string? LogoUrl,
        string? FaviconUrl,
        Guid? FeaturedPostId,
        int ViewCountDelayMs
    );
}
