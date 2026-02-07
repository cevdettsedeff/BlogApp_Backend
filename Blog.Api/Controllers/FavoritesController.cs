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

/// <summary>
/// Kullanıcı favori işlemleri.
/// </summary>
[ApiController]
[Route("api/me/favorites")]
[Authorize]
public sealed class FavoritesController : ControllerBase
{
    /// <summary>
    /// Post'u favorilere ekler.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AddFavoriteResponse>> Add(
        [FromServices] IAddFavoriteHandler handler,
        [FromBody] AddFavoriteRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// Favorilerden çıkarır.
    /// </summary>
    [HttpDelete("{postId:guid}")]
    public async Task<ActionResult<RemoveFavoriteResponse>> Remove(
        [FromServices] IRemoveFavoriteHandler handler,
        [FromRoute] Guid postId,
        CancellationToken ct)
        => Ok(await handler.Handle(new RemoveFavoriteRequest(postId), ct));

    /// <summary>
    /// Favori postları listeler.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResponse<FavoritePostDto>>> List(
        [FromServices] IListMyFavoritesHandler handler,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await handler.Handle(new ListMyFavoritesQuery(new PagedRequest(page, pageSize)), ct));

    /// <summary>
    /// Post favori mi kontrol eder.
    /// </summary>
    [HttpGet("{postId:guid}")]
    public async Task<ActionResult<IsFavoriteResponse>> IsFavorite(
        [FromServices] IIsFavoriteHandler handler,
        [FromRoute] Guid postId,
        CancellationToken ct)
        => Ok(await handler.Handle(new IsFavoriteQuery(postId), ct));
}
