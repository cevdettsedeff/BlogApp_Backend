using Blog.Domain.Common;

namespace Blog.Domain.Entities
{
    public sealed class AuditLog : AuditableEntity
    {
        public Guid? UserId { get; set; }
        public User? User { get; set; }

        public string Action { get; set; } = null!;
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? Data { get; set; }
    }
}
