using Blog.Domain.Common;

namespace Blog.Domain.Entities;

public sealed class UserSupportRequest : AuditableEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string Subject { get; set; } = null!;
    public string Content { get; set; } = null!;
    public string Status { get; set; } = "Open";
}

