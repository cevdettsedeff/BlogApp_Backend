using Blog.Application.Features.Posts.Contracts.GetPostById;

namespace Blog.Application.Features.Posts.Handlers.GetPostById;

public interface IGetPostByIdHandler
{
    Task<AdminPostDetailDto> Handle(GetPostByIdQuery query, CancellationToken ct);
}
