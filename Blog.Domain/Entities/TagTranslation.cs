using Blog.Domain.Enums;

namespace Blog.Domain.Entities;

public sealed class TagTranslation
{
    public Guid Id { get; set; }

    public Guid TagId { get; set; }
    public Tag Tag { get; set; } = null!;

    public LanguageCode Language { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
}
