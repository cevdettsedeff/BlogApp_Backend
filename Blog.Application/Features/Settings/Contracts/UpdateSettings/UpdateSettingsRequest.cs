namespace Blog.Application.Features.Settings.Contracts.UpdateSettings
{
    public sealed record UpdateSettingsRequest(
        string Language,
        string SiteTitle,
        string SiteDescription,
        string ThemeMode, // Light/Dark/Auto
        bool NewsletterEnabled,
        string NewsletterTitle,
        string NewsletterDescription,
        string? LogoUrl,
        string? FaviconUrl,
        Guid? FeaturedPostId,
        int ViewCountDelayMs
    );
}
