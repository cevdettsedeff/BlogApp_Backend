using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.Posts.Contracts.ListPosts
{
    public sealed record PostListQuery(
        string? CategorySlug,
        string? Q,
        string? Tag,
        PagedRequest Paging
    );
}
