using Blog.Application.Features.Comments.Contracts.DeleteComment;

namespace Blog.Application.Features.Comments.Handlers.DeleteComment;

public interface IDeleteCommentHandler
{
    Task<DeleteCommentResponse> Handle(DeleteCommentRequest request, CancellationToken ct);
}
