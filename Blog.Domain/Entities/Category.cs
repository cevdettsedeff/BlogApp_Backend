using Blog.Domain.Common;

namespace Blog.Domain.Entities
{
    public class Category : AuditableEntity
    {
        public string? ImageUrl { get; set; }

        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<CategoryTranslation> Translations { get; set; } = new List<CategoryTranslation>();
    }
}
