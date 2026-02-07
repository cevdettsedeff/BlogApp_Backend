using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations;

public sealed class TagTranslationConfiguration : IEntityTypeConfiguration<TagTranslation>
{
    public void Configure(EntityTypeBuilder<TagTranslation> b)
    {
        b.ToTable("tag_translations");

        b.HasKey(x => x.Id);

        b.Property(x => x.Name).HasMaxLength(80).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(120).IsRequired();

        b.HasOne(x => x.Tag)
            .WithMany(t => t.Translations)
            .HasForeignKey(x => x.TagId);

        b.HasIndex(x => new { x.TagId, x.Language }).IsUnique();
        b.HasIndex(x => new { x.Language, x.Slug }).IsUnique();
    }
}
