using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Abstractions.Persistence
{
    public interface IAppDbContext
    {
        DbSet<User> Users { get; }
        DbSet<AuthorProfile> AuthorProfiles { get; }
        DbSet<Post> Posts { get; }
        DbSet<Category> Categories { get; }
        DbSet<Comment> Comments { get; }
        DbSet<SiteSettings> SiteSettings { get; }
        DbSet<UserRefreshToken> UserRefreshTokens { get; }


        // (Bir sonraki adımda eklenecek ama şimdiden uyumlu)
        DbSet<UserFavoritePost> UserFavoritePosts { get; }
        DbSet<UserExternalLogin> UserExternalLogins { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
