using Blog.Application.Features.Posts.Contracts.CreatePost;

namespace Blog.Application.Features.Posts.Handlers.CreatePost;

public interface ICreatePostHandler
{
    Task<CreatePostResponse> Handle(CreatePostRequest request, CancellationToken ct);

}