using Blog.Application.Common.Contracts.Paging;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Comments.Contracts.ListPendingComments;

namespace Blog.Application.Features.Comments.Handlers.ListPendingComments;

public interface IListPendingCommentsHandler
{
    Task<PagedResponse<PendingCommentDto>> Handle(ListPendingCommentsQuery query, CancellationToken ct);
}
