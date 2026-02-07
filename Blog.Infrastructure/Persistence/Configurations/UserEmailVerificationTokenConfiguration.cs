using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations;

public sealed class UserEmailVerificationTokenConfiguration : IEntityTypeConfiguration<UserEmailVerificationToken>
{
    public void Configure(EntityTypeBuilder<UserEmailVerificationToken> b)
    {
        b.ToTable("user_email_verification_tokens");

        b.HasKey(x => x.Id);

        b.Property(x => x.TokenHash).HasMaxLength(200).IsRequired();
        b.Property(x => x.ExpiresAt).IsRequired();

        b.HasIndex(x => x.TokenHash).IsUnique();
        b.HasIndex(x => x.UserId);

        b.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
