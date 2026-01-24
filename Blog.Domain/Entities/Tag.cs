namespace Blog.Domain.Entities;

public sealed class Tag
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;

    public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
}
