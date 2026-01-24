using Blog.Application.Features.Posts.Contracts.GetPostBySlug;

namespace Blog.Application.Features.Posts.Handlers.GetPostBySlug;

public interface IGetPostBySlugHandler
{
    Task<PostDetailDto> Handle(GetPostBySlugQuery query, CancellationToken ct);
}
