using Blog.Application.Features.Comments.Contracts.ReactComment;

namespace Blog.Application.Features.Comments.Handlers.ReactComment
{
    public interface ILikeCommentHandler
    {
        Task<ReactCommentResponse> Handle(Guid commentId, CancellationToken ct);
    }
}
