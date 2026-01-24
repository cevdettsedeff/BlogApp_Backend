using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.Favorites.Contracts.ListMyFavorites
{
    public sealed record ListMyFavoritesQuery(PagedRequest Paging);

}
