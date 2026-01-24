using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Blog.Infrastructure.Persistence.Configurations
{
    public class UserFavoritePostConfiguration : IEntityTypeConfiguration<UserFavoritePost>
    {
        public void Configure(EntityTypeBuilder<UserFavoritePost> b)
        {
            b.ToTable("user_favorite_posts");
            b.HasKey(x => x.Id);

            b.Property(x => x.CreatedAt).IsRequired();

            // Aynı user aynı postu 2 kere favorileyemesin
            b.HasIndex(x => new { x.UserId, x.PostId }).IsUnique();

            b.HasOne(x => x.User)
                .WithMany(x => x.FavoritePosts)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Post)
                .WithMany() // Post tarafında Favorite collection tutmak istemiyoruz
                .HasForeignKey(x => x.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            // Performans
            b.HasIndex(x => x.UserId);
            b.HasIndex(x => x.PostId);
        }
    }
}
