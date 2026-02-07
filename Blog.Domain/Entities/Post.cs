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
    public class Post : AuditableEntity
    {
        public string Title { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string Summary { get; set; } = null!;
        public string Content { get; set; } = null!; // Markdown/HTML
        public LanguageCode Language { get; set; } = LanguageCode.Tr;

        public string? CoverImageUrl { get; set; }

        public PostStatus Status { get; set; } = PostStatus.Draft;
        public DateTimeOffset? PublishedAt { get; set; }

        // AuthorProfile ilişkisi
        public Guid AuthorId { get; set; }
        public AuthorProfile Author { get; set; } = null!;

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public long ViewCount { get; set; } // seed’de dolduracağız

        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    }
}
