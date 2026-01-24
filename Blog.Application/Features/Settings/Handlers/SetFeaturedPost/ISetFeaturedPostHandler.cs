using Blog.Application.Features.Settings.Contracts.SetFeaturedPost;

namespace Blog.Application.Features.Settings.Handlers.SetFeaturedPost;

public interface ISetFeaturedPostHandler
{
    Task<SetFeaturedPostResponse> Handle(SetFeaturedPostRequest request, CancellationToken ct);
}
