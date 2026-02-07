using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations;

public sealed class CommentReactionConfiguration : IEntityTypeConfiguration<CommentReaction>
{
    public void Configure(EntityTypeBuilder<CommentReaction> b)
    {
        b.ToTable("comment_reactions");

        b.HasKey(x => x.Id);

        b.HasOne(x => x.Comment)
            .WithMany(c => c.Reactions)
            .HasForeignKey(x => x.CommentId);

        b.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId);

        b.HasIndex(x => new { x.UserId, x.CommentId }).IsUnique();
    }
}
