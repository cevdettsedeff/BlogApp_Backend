using Blog.Domain.Common;

namespace Blog.Domain.Entities;

public class UserRefreshToken : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    // DB'de hash tutuyoruz (raw token tutulmaz).
    public string TokenHash { get; set; } = null!;

    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public string? ReplacedByTokenHash { get; set; }
    public string? CreatedByIp { get; set; }
    public string? CreatedByUa { get; set; }
    public string? RevokedByIp { get; set; }
    public string? RevokedByUa { get; set; }

    public bool IsRevoked => RevokedAt != null;
    public bool IsExpired(DateTimeOffset now) => ExpiresAt <= now;
}
