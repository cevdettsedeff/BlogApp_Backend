namespace Blog.Application.Features.Posts.Contracts.AdminListPosts;

public sealed record AdminPostListItemDto(
    Guid Id,
    string Title,
    string Slug,
    string Language,
    string Status,
    string CategoryName,
    string AuthorDisplayName,
    DateTimeOffset CreatedAt,
    DateTimeOffset? PublishedAt
);
