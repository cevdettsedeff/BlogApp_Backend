using Blog.Application.Common.Contracts.Paging;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Posts.Contracts.ListPosts;

namespace Blog.Application.Features.Posts.Handlers.ListPosts;

public interface IListPostsHandler
{
    Task<PagedResponse<PostListItemDto>> Handle(PostListQuery query, CancellationToken ct);
}
