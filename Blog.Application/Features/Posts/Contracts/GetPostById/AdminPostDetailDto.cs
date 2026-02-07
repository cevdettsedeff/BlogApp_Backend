namespace Blog.Application.Features.Posts.Contracts.GetPostById;

public sealed record AdminPostDetailDto(
    Guid Id,
    string Title,
    string Slug,
    string Summary,
    string Content,
    string? CoverImageUrl,
    string Language,
    string Status,
    Guid CategoryId,
    string CategoryName,
    Guid AuthorId,
    string AuthorDisplayName,
    DateTimeOffset CreatedAt,
    DateTimeOffset? PublishedAt
);
