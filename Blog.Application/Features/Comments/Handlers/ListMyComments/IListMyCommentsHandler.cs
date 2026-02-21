using Blog.Application.Features.Comments.Contracts.ListMyComments;
using Blog.Application.Features.Comments.Contracts.ListPendingComments;

namespace Blog.Application.Features.Comments.Handlers.ListMyComments
{
    public interface IListMyCommentsHandler
    {
        Task<IReadOnlyList<PendingCommentDto>> Handle(ListMyCommentsQuery query, CancellationToken ct);
    }
}
