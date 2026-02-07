namespace Blog.Application.Features.Comments.Contracts.CreateComment
{
    public sealed record CreateCommentRequest(
        Guid PostId,
        string Content,
        Guid? UserId,
        string? GuestName,
        string? GuestEmail,
        Guid? ParentCommentId
    );
}
