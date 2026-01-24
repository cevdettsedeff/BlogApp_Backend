using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations
{
    public class UserExternalLoginConfiguration : IEntityTypeConfiguration<UserExternalLogin>
    {
        public void Configure(EntityTypeBuilder<UserExternalLogin> b)
        {
            b.ToTable("user_external_logins");
            b.HasKey(x => x.Id);

            b.Property(x => x.Provider).HasMaxLength(30).IsRequired();
            b.Property(x => x.ProviderUserId).HasMaxLength(150).IsRequired();
            b.Property(x => x.Email).HasMaxLength(120);

            b.Property(x => x.CreatedAt).IsRequired();

            // Her provider+providerUserId unique olmalı (Google sub tekil)
            b.HasIndex(x => new { x.Provider, x.ProviderUserId }).IsUnique();

            // Bir kullanıcının aynı provider'ı 2 kez bağlamasını engelle (opsiyonel ama önerilir)
            b.HasIndex(x => new { x.UserId, x.Provider }).IsUnique();

            b.HasOne(x => x.User)
                .WithMany(x => x.ExternalLogins)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Performans
            b.HasIndex(x => x.UserId);
        }
    }
}
