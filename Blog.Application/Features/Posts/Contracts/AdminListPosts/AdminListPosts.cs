
using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.Posts.Contracts.AdminListPosts;

public sealed record AdminListPostsQuery(
    string? Q,
    string? CategorySlug,
    string? Status, // Draft/Published/Archived vs
    PagedRequest Paging
);
