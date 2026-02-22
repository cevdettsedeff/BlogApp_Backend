namespace Blog.Application.Features.Comments.Contracts.Realtime;

public sealed record CommentCreatedNotification(
    Guid CommentId,
    Guid PostId,
    string PostTitle,
    string? UserDisplayName,
    string? GuestName,
    DateTimeOffset CreatedAt
);
