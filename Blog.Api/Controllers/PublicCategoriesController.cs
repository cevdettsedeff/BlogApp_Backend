using Blog.Api.Options;
using Blog.Application.Common.Localization;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Categories.Contracts.ListCategoryCards;
using Blog.Application.Features.Categories.Contracts.ListCategories;
using Blog.Application.Features.Categories.Handlers.GetCategoryBySlug;
using Blog.Application.Features.Categories.Handlers.ListCategoryCards;
using Blog.Application.Features.Categories.Handlers.ListCategories;
using Blog.Application.Features.Posts.Contracts.ListPosts;
using Blog.Application.Features.Posts.Handlers.ListPosts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Blog.Api.Controllers;

/// <summary>
/// Public kategori endpoint'leri.
/// </summary>
[ApiController]
[Route("api/{lang:regex(^tr|en$)}/categories")]
public sealed class PublicCategoriesController : ControllerBase
{
    /// <summary>
    /// Kategorileri listeler (navbar gibi alanlar için).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> List(
        [FromServices] IListCategoriesHandler handler,
        [FromRoute] string lang,
        CancellationToken ct)
    {
        var language = SupportedLanguages.ParseOrDefault(lang);
        var res = await handler.Handle(new ListCategoriesQuery(language), ct);
        return Ok(res);
    }

    /// <summary>
    /// Kategori kartları için görselli liste döner.
    /// </summary>
    [HttpGet("cards")]
    public async Task<ActionResult<IReadOnlyList<CategoryCardDto>>> ListCards(
        [FromServices] IListCategoryCardsHandler handler,
        [FromRoute] string lang,
        CancellationToken ct)
    {
        var language = SupportedLanguages.ParseOrDefault(lang);
        var res = await handler.Handle(new ListCategoryCardsQuery(language), ct);
        return Ok(res);
    }

    /// <summary>
    /// Slug ile kategori getirir.
    /// </summary>
    [HttpGet("{slug}")]
    public async Task<ActionResult<CategoryDto>> GetBySlug(
        [FromServices] IGetCategoryBySlugHandler handler,
        [FromRoute] string lang,
        [FromRoute] string slug,
        CancellationToken ct)
    {
        var language = SupportedLanguages.ParseOrDefault(lang);
        var res = await handler.Handle(slug, language, ct);
        return Ok(res);
    }

    /// <summary>
    /// Slug ile kategoriye ait yazıları sayfalı döner.
    /// </summary>
    [HttpGet("{slug}/posts")]
    public async Task<ActionResult<PagedResponse<PostListItemDto>>> ListPostsByCategory(
        [FromServices] IListPostsHandler handler,
        [FromServices] IOptions<PostsPagingOptions> pagingOptions,
        [FromRoute] string lang,
        [FromRoute] string slug,
        [FromQuery] int page = 1,
        [FromQuery] int? pageSize = null,
        CancellationToken ct = default)
    {
        var language = SupportedLanguages.ParseOrDefault(lang);
        var opt = pagingOptions.Value;

        var size = pageSize.HasValue && pageSize.Value > 0
            ? Math.Min(pageSize.Value, opt.MaxPageSize)
            : opt.DefaultPageSize;

        var safePage = page > 0 ? page : 1;

        var query = new PostListQuery(
            Language: language,
            CategorySlug: slug,
            Q: null,
            Tag: null,
            Paging: new PagedRequest(safePage, size)
        );

        var res = await handler.Handle(query, ct);
        return Ok(res);
    }
}
