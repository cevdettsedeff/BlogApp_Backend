namespace Blog.Application.Features.Comments.Contracts.ReactComment
{
    public sealed record ReactCommentResponse(
        bool Success,
        long LikeCount,
        long DislikeCount
    );
}
