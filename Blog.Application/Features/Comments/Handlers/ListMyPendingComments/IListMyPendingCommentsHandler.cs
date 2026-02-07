using Blog.Application.Features.Comments.Contracts.ListMyPendingComments;
using Blog.Application.Features.Comments.Contracts.ListPendingComments;

namespace Blog.Application.Features.Comments.Handlers.ListMyPendingComments
{
    public interface IListMyPendingCommentsHandler
    {
        Task<IReadOnlyList<PendingCommentDto>> Handle(ListMyPendingCommentsQuery query, CancellationToken ct);
    }
}
