using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.Comments.Contracts.ListMyComments
{
    public sealed record ListMyCommentsQuery(Guid? PostId, PagedRequest Paging);
}
