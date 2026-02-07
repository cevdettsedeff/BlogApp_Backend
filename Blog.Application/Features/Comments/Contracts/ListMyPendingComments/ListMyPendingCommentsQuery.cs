using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.Comments.Contracts.ListMyPendingComments
{
    public sealed record ListMyPendingCommentsQuery(Guid? PostId, PagedRequest Paging);
}
