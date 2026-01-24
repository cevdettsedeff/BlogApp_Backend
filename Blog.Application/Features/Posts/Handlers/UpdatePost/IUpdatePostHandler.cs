using Blog.Application.Features.Posts.Contracts.UpdatePost;

namespace Blog.Application.Features.Posts.Handlers.UpdatePost;

public interface IUpdatePostHandler
{
    Task<UpdatePostResponse> Handle(Guid id, UpdatePostRequest request, CancellationToken ct);
}