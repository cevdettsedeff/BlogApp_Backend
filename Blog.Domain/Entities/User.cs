using Blog.Domain.Common;
using Blog.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Blog.Domain.Entities
{
    public class User : AuditableEntity
    {
        public string DisplayName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? PasswordHash { get; set; } // Google login’de boş olabilir.
        public UserRole Role { get; set; } = UserRole.User; // Default Kullanıcılar.
        public DateTimeOffset? EmailVerifiedAt { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public string? TwoFactorSecret { get; set; }
        public int AccessFailedCount { get; set; }
        public DateTimeOffset? LockoutEndAt { get; set; }
        public DateTimeOffset? LastLoginAt { get; set; }

        public string? LinkedInUrl { get; set; }
        public string? InstagramUrl { get; set; }
        public string? AvatarUrl { get; set; }

        public ICollection<UserFavoritePost> FavoritePosts { get; set; } = new List<UserFavoritePost>();
        public ICollection<UserSupportRequest> SupportRequests { get; set; } = new List<UserSupportRequest>();
        public ICollection<UserExternalLogin> ExternalLogins { get; set; } = new List<UserExternalLogin>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
