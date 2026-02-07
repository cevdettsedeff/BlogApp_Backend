using Blog.Application.Features.Comments.Contracts.ReactComment;

namespace Blog.Application.Features.Comments.Handlers.ReactComment
{
    public interface IDislikeCommentHandler
    {
        Task<ReactCommentResponse> Handle(Guid commentId, CancellationToken ct);
    }
}
