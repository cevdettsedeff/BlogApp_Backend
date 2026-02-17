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
        DbSet<CategoryTranslation> CategoryTranslations { get; }
        DbSet<Comment> Comments { get; }
        DbSet<CommentReaction> CommentReactions { get; }
        DbSet<SiteSettings> SiteSettings { get; }
        DbSet<SiteSettingsTranslation> SiteSettingsTranslations { get; }
        DbSet<UserRefreshToken> UserRefreshTokens { get; }
        DbSet<UserEmailVerificationToken> UserEmailVerificationTokens { get; }
        DbSet<UserPasswordResetToken> UserPasswordResetTokens { get; }
        DbSet<AuditLog> AuditLogs { get; }
        DbSet<UserSupportRequest> UserSupportRequests { get; }


        // (Bir sonraki adımda eklenecek ama şimdiden uyumlu)
        DbSet<UserFavoritePost> UserFavoritePosts { get; }
        DbSet<UserExternalLogin> UserExternalLogins { get; }
        DbSet<Tag> Tags { get; }
        DbSet<TagTranslation> TagTranslations { get; }
        DbSet<PostTag> PostTags { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
