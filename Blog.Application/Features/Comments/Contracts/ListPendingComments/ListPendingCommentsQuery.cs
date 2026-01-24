using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.Comments.Contracts.ListPendingComments
{
    public sealed record ListPendingCommentsQuery(PagedRequest Paging);

}
