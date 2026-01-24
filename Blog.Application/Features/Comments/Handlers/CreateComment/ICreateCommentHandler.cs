using Blog.Application.Features.Comments.Contracts.CreateComment;

namespace Blog.Application.Features.Comments.Handlers.CreateComment;

public interface ICreateCommentHandler
{
    Task<CreateCommentResponse> Handle(CreateCommentRequest request, CancellationToken ct);
}
