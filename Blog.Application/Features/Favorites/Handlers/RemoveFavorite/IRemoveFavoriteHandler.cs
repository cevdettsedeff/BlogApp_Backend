using Blog.Application.Features.Favorites.Contracts.RemoveFavorite;

namespace Blog.Application.Features.Favorites.Handlers.RemoveFavorite;

public interface IRemoveFavoriteHandler
{
    Task<RemoveFavoriteResponse> Handle(RemoveFavoriteRequest request, CancellationToken ct);
}
