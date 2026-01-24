using Blog.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Domain.Entities
{
    public class SiteSettings : AuditableEntity
    {
        public string SiteTitle { get; set; } = "Bilgi Blogu";
        public string SiteDescription { get; set; } = "Teknoloji, gezi ve kariyer üzerine paylaşımlar";

        // Light / Dark / Auto gibi bir string ile basit başlıyoruz
        public string ThemeMode { get; set; } = "Auto";

        public bool NewsletterEnabled { get; set; } = true;
        public string NewsletterTitle { get; set; } = "Yeni yazılardan haberdar ol";
        public string NewsletterDescription { get; set; } = "Haftada bir e-posta, spam yok";

        public string? LogoUrl { get; set; }
        public string? FaviconUrl { get; set; }

        public Guid? FeaturedPostId { get; set; } // opsiyonel
    }
}
