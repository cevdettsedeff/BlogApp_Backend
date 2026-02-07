using Blog.Domain.Common;
using Blog.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Domain.Entities
{
    public class Comment : AuditableEntity
    {
        public Guid PostId { get; set; }
        public Post Post { get; set; } = null!;

        // Login'li kullanıcı yorumu (opsiyonel)
        public Guid? UserId { get; set; }
        public User? User { get; set; }

        // Guest yorum (opsiyonel)
        public string? GuestName { get; set; }
        public string? GuestEmail { get; set; }

        public string Content { get; set; } = null!;
        public CommentStatus Status { get; set; } = CommentStatus.Pending;

        public Guid? ParentCommentId { get; set; }
        public Comment? ParentComment { get; set; }
        public ICollection<Comment> Replies { get; set; } = new List<Comment>();

        public long LikeCount { get; set; }
        public long DislikeCount { get; set; }

        public ICollection<CommentReaction> Reactions { get; set; } = new List<CommentReaction>();
    }
}
