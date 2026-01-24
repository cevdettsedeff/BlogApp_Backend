using Blog.Application.Common.Contracts.Paging;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Favorites.Contracts.ListMyFavorites;

namespace Blog.Application.Features.Favorites.Handlers.ListMyFavorites;

public interface IListMyFavoritesHandler
{
    Task<PagedResponse<FavoritePostDto>> Handle(ListMyFavoritesQuery query, CancellationToken ct);
}
