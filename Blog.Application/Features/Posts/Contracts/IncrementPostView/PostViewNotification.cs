namespace Blog.Application.Features.Posts.Contracts.IncrementPostView;

public sealed record PostViewNotification(
    Guid PostId,
    string Title,
    long ViewCount,
    DateTimeOffset CreatedAt
);
