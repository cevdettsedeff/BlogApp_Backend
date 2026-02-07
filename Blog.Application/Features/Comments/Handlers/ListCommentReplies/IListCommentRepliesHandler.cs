using Blog.Application.Features.Comments.Contracts.ListCommentReplies;
using Blog.Application.Features.Comments.Contracts.ListCommentsByPost;

namespace Blog.Application.Features.Comments.Handlers.ListCommentReplies
{
    public interface IListCommentRepliesHandler
    {
        Task<IReadOnlyList<CommentDto>> Handle(ListCommentRepliesQuery query, CancellationToken ct);
    }
}
