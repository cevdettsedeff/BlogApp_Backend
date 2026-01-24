using Blog.Application.Features.Posts.Contracts.DeletePost;

namespace Blog.Application.Features.Posts.Handlers.DeletePost;

public interface IDeletePostHandler
{
    Task<DeletePostResponse> Handle(DeletePostRequest request, CancellationToken ct);
}
