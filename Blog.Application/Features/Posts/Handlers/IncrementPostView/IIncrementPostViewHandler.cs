using Blog.Application.Features.Posts.Contracts.IncrementPostView;

namespace Blog.Application.Features.Posts.Handlers.IncrementPostView;

public interface IIncrementPostViewHandler
{
    Task<IncrementPostViewResponse> Handle(IncrementPostViewRequest request, CancellationToken ct);
}
