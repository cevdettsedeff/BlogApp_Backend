using Blog.Application.Features.Favorites.Contracts.AddFavorite;

namespace Blog.Application.Features.Favorites.Handlers.AddFavorite;

public interface IAddFavoriteHandler
{
    Task<AddFavoriteResponse> Handle(AddFavoriteRequest request, CancellationToken ct);
}
