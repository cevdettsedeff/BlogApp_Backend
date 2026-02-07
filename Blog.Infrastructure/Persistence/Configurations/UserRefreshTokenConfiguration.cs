using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations;

public class UserRefreshTokenConfiguration : IEntityTypeConfiguration<UserRefreshToken>
{
    public void Configure(EntityTypeBuilder<UserRefreshToken> b)
    {
        b.ToTable("user_refresh_tokens");
        b.HasKey(x => x.Id);

        b.Property(x => x.TokenHash).HasMaxLength(200).IsRequired();
        b.Property(x => x.ExpiresAt).IsRequired();
        b.Property(x => x.ReplacedByTokenHash).HasMaxLength(200);
        b.Property(x => x.CreatedByIp).HasMaxLength(64);
        b.Property(x => x.CreatedByUa).HasMaxLength(300);
        b.Property(x => x.RevokedByIp).HasMaxLength(64);
        b.Property(x => x.RevokedByUa).HasMaxLength(300);

        b.HasIndex(x => x.TokenHash).IsUnique();
        b.HasIndex(x => x.UserId);

        b.HasOne(x => x.User)
            .WithMany() // User tarafında collection tutmak zorunda değiliz
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
