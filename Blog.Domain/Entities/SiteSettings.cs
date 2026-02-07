using Blog.Domain.Common;

namespace Blog.Domain.Entities
{
    public class SiteSettings : AuditableEntity
    {
        // Non-translatable
        public string ThemeMode { get; set; } = "Auto";
        public bool NewsletterEnabled { get; set; } = true;
        public string? LogoUrl { get; set; }
        public string? FaviconUrl { get; set; }
        public Guid? FeaturedPostId { get; set; } // opsiyonel
        public int ViewCountDelayMs { get; set; } = 10000;

        public ICollection<SiteSettingsTranslation> Translations { get; set; } = new List<SiteSettingsTranslation>();
    }
}
