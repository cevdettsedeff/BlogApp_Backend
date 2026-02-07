using Blog.Domain.Common;
using Blog.Domain.Enums;

namespace Blog.Domain.Entities
{
    public sealed class SiteSettingsTranslation : AuditableEntity
    {
        public Guid SiteSettingsId { get; set; }
        public SiteSettings SiteSettings { get; set; } = null!;

        public LanguageCode Language { get; set; }
        public string SiteTitle { get; set; } = null!;
        public string SiteDescription { get; set; } = null!;
        public string NewsletterTitle { get; set; } = null!;
        public string NewsletterDescription { get; set; } = null!;
    }
}
