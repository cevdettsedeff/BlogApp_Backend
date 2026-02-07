namespace Blog.Domain.Entities;

public sealed class Tag
{
    public Guid Id { get; set; }

    public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
    public ICollection<TagTranslation> Translations { get; set; } = new List<TagTranslation>();
}
