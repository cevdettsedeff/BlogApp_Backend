using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.Comments.Contracts.ListCommentsByPost
{
    public sealed record ListCommentsByPostQuery(Guid PostId, PagedRequest Paging);
}
