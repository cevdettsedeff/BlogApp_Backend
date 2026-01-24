using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations;

public sealed class PostTagConfiguration : IEntityTypeConfiguration<PostTag>
{
    public void Configure(EntityTypeBuilder<PostTag> b)
    {
        b.ToTable("post_tags");

        b.HasKey(x => new { x.PostId, x.TagId });

        b.HasOne(x => x.Post)
            .WithMany(p => p.PostTags)
            .HasForeignKey(x => x.PostId);

        b.HasOne(x => x.Tag)
            .WithMany(t => t.PostTags)
            .HasForeignKey(x => x.TagId);
    }
}
