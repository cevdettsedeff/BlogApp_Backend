using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations;

public sealed class CategoryTranslationConfiguration : IEntityTypeConfiguration<CategoryTranslation>
{
    public void Configure(EntityTypeBuilder<CategoryTranslation> b)
    {
        b.ToTable("category_translations");

        b.HasKey(x => x.Id);

        b.Property(x => x.Name).HasMaxLength(60).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(80).IsRequired();

        b.HasOne(x => x.Category)
            .WithMany(c => c.Translations)
            .HasForeignKey(x => x.CategoryId);

        b.HasIndex(x => new { x.CategoryId, x.Language }).IsUnique();
        b.HasIndex(x => new { x.Language, x.Slug }).IsUnique();
    }
}
