namespace Blog.Application.Features.Posts.Contracts.GetPostBySlug;

public sealed record PostDetailDto(
    Guid Id,
    string Title,
    string Slug,

    string Summary,
    string Content,
    string? CoverImageUrl,

    // Category
    string CategoryName,
    string CategorySlug,

    // Author
    string AuthorDisplayName,

    // Meta
    DateTimeOffset? PublishedAt,
    long ViewCount,
    int ReadingTimeMinutes,

    // Tags
    IReadOnlyList<string> Tags,

    // Related
    IReadOnlyList<RelatedPostDto> RelatedPosts
);

// Sadece bu feature'a ait olduğu için buraya koyduk. 
public sealed record RelatedPostDto(
    Guid Id,
    string Title,
    string Slug,
    string? CoverImageUrl,
    string CategorySlug,
    DateTimeOffset? PublishedAt
);
