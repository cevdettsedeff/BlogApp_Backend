using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.Posts.Contracts.ListPosts
{
    public sealed record PostListQuery(
        Blog.Domain.Enums.LanguageCode Language,
        string? CategorySlug,
        string? Q,
        string? Tag,
        PagedRequest Paging
    );
}
