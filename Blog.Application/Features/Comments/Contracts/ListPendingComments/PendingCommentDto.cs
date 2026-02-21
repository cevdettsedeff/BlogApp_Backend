namespace Blog.Application.Features.Comments.Contracts.ListPendingComments
{
    public sealed record PendingCommentDto(
        Guid Id,
        Guid PostId,
        string? PostSlug,
        Guid? ParentCommentId,
        string PostTitle,
        string Content,
        string? UserDisplayName,
        string? GuestName,
        string Status,
        DateTimeOffset CreatedAt,
        long LikeCount,
        long DislikeCount
    );
}
