using Blog.Domain.Enums;

namespace Blog.Domain.Entities
{
    public sealed class CommentReaction
    {
        public Guid Id { get; set; }
        public Guid CommentId { get; set; }
        public Comment Comment { get; set; } = null!;

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public CommentReactionType Type { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
