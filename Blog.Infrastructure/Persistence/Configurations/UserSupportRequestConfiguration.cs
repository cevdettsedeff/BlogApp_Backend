using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations;

public sealed class UserSupportRequestConfiguration : IEntityTypeConfiguration<UserSupportRequest>
{
    public void Configure(EntityTypeBuilder<UserSupportRequest> b)
    {
        b.ToTable("user_support_requests");
        b.HasKey(x => x.Id);

        b.Property(x => x.Subject)
            .IsRequired()
            .HasMaxLength(160);

        b.Property(x => x.Content)
            .IsRequired()
            .HasMaxLength(4000);

        b.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(32)
            .HasDefaultValue("Open");

        b.Property(x => x.CreatedAt).IsRequired();

        b.HasOne(x => x.User)
            .WithMany(x => x.SupportRequests)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasIndex(x => x.UserId);
        b.HasIndex(x => x.CreatedAt);
        b.HasIndex(x => x.Status);
    }
}

