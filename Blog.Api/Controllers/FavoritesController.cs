using Blog.Application.Common.Contracts.Paging;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Favorites.Contracts.AddFavorite;
using Blog.Application.Features.Favorites.Contracts.IsFavorite;
using Blog.Application.Features.Favorites.Contracts.ListMyFavorites;
using Blog.Application.Features.Favorites.Contracts.RemoveFavorite;
using Blog.Application.Features.Favorites.Handlers.AddFavorite;
using Blog.Application.Features.Favorites.Handlers.IsFavorite;
using Blog.Application.Features.Favorites.Handlers.ListMyFavorites;
using Blog.Application.Features.Favorites.Handlers.RemoveFavorite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/me/favorites")]
[Authorize]
public sealed class FavoritesController : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AddFavoriteResponse>> Add(
        [FromServices] IAddFavoriteHandler handler,
        [FromBody] AddFavoriteRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpDelete("{postId:guid}")]
    public async Task<ActionResult<RemoveFavoriteResponse>> Remove(
        [FromServices] IRemoveFavoriteHandler handler,
        [FromRoute] Guid postId,
        CancellationToken ct)
        => Ok(await handler.Handle(new RemoveFavoriteRequest(postId), ct));

    [HttpGet]
    public async Task<ActionResult<PagedResponse<FavoritePostDto>>> List(
        [FromServices] IListMyFavoritesHandler handler,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await handler.Handle(new ListMyFavoritesQuery(new PagedRequest(page, pageSize)), ct));

    [HttpGet("{postId:guid}")]
    public async Task<ActionResult<IsFavoriteResponse>> IsFavorite(
        [FromServices] IIsFavoriteHandler handler,
        [FromRoute] Guid postId,
        CancellationToken ct)
        => Ok(await handler.Handle(new IsFavoriteQuery(postId), ct));
}
