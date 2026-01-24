using Blog.Application.Common.Contracts.Paging;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Posts.Contracts.AdminListPosts;

namespace Blog.Application.Features.Posts.Handlers.AdminListPosts;

public interface IAdminListPostsHandler
{
    Task<PagedResponse<AdminPostListItemDto>> Handle(AdminListPostsQuery query, CancellationToken ct);
}
