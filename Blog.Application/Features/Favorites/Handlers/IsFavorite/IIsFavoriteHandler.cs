using Blog.Application.Features.Favorites.Contracts.IsFavorite;

namespace Blog.Application.Features.Favorites.Handlers.IsFavorite;

public interface IIsFavoriteHandler
{
    Task<IsFavoriteResponse> Handle(IsFavoriteQuery query, CancellationToken ct);
}
