using Blog.Domain.Common;
using Blog.Domain.Enums;

namespace Blog.Domain.Entities
{
    public sealed class CategoryTranslation : AuditableEntity
    {
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public LanguageCode Language { get; set; }
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
    }
}
