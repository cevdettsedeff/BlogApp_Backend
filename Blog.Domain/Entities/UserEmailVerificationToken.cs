using Blog.Domain.Common;

namespace Blog.Domain.Entities
{
    public sealed class UserEmailVerificationToken : AuditableEntity
    {
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public string TokenHash { get; set; } = null!;
        public DateTimeOffset ExpiresAt { get; set; }
        public DateTimeOffset? UsedAt { get; set; }

        public bool IsUsed => UsedAt != null;
        public bool IsExpired(DateTimeOffset now) => ExpiresAt <= now;
    }
}
