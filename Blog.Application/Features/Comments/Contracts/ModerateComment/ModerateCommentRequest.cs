namespace Blog.Application.Features.Comments.Contracts.ModerateComment
{
    public sealed record ModerateCommentRequest(
        Guid CommentId,
        string Status // Pending/Approved/Spam
    );
}
