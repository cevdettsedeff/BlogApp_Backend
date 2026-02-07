namespace Blog.Application.Features.Comments.Contracts.ListCommentsByPost
{
    public sealed record CommentDto(
        Guid Id,
        Guid PostId,
        Guid? ParentCommentId,
        string Content,
        string Status,
        string? UserDisplayName,
        string? GuestName,
        DateTimeOffset CreatedAt,
        long LikeCount,
        long DislikeCount,
        string? UserReaction,
        IReadOnlyList<CommentDto> Replies
    );
}
