namespace Blog.Application.Features.Comments.Contracts.ListCommentsByPost
{
    public sealed record CommentDto(
        Guid Id,
        Guid PostId,
        string Content,
        string Status,
        string? UserDisplayName,
        string? GuestName,
        DateTimeOffset CreatedAt
    );
}
