using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations;

public sealed class SiteSettingsTranslationConfiguration : IEntityTypeConfiguration<SiteSettingsTranslation>
{
    public void Configure(EntityTypeBuilder<SiteSettingsTranslation> b)
    {
        b.ToTable("site_settings_translations");

        b.HasKey(x => x.Id);

        b.Property(x => x.SiteTitle).HasMaxLength(80).IsRequired();
        b.Property(x => x.SiteDescription).HasMaxLength(240).IsRequired();
        b.Property(x => x.NewsletterTitle).HasMaxLength(80).IsRequired();
        b.Property(x => x.NewsletterDescription).HasMaxLength(200).IsRequired();

        b.HasOne(x => x.SiteSettings)
            .WithMany(s => s.Translations)
            .HasForeignKey(x => x.SiteSettingsId);

        b.HasIndex(x => new { x.SiteSettingsId, x.Language }).IsUnique();
    }
}
