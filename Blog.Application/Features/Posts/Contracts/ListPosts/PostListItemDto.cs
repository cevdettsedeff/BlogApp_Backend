namespace Blog.Application.Features.Posts.Contracts.ListPosts;

public sealed record PostListItemDto(
    Guid Id,
    string Title,
    string Slug,
    string Summary,
    string? CoverImageUrl,

    // Category
    string CategoryName,
    string CategorySlug,

    // Author
    string AuthorDisplayName,

    // Meta
    DateTimeOffset? PublishedAt,
    long ViewCount
);

