using Blog.Application.Features.Comments.Contracts.ModerateComment;

namespace Blog.Application.Features.Comments.Handlers.ModerateComment;

public interface IModerateCommentHandler
{
    Task<ModerateCommentResponse> Handle(ModerateCommentRequest request, CancellationToken ct);
}
