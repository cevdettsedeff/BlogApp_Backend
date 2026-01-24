using Blog.Application.Features.Comments.Contracts.ListCommentsByPost;

namespace Blog.Application.Features.Comments.Handlers.ListCommentsByPost;

public interface IListCommentsByPostHandler
{
    Task<IReadOnlyList<CommentDto>> Handle(ListCommentsByPostQuery query, CancellationToken ct);
}
