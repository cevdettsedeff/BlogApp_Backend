namespace Blog.Application.Features.Posts.Contracts.AuthorListPosts;

public sealed record AuthorPostListItemDto(
    Guid Id,
    string Title,
    string Slug,
    string Language,
    string Status,
    string CategoryName,
    DateTimeOffset CreatedAt,
    DateTimeOffset? PublishedAt
);
