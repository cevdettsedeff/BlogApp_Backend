using Blog.Application.Features.Categories.Contracts.ListCategories;
using Blog.Application.Features.Categories.Handlers.GetCategoryBySlug;
using Blog.Application.Features.Categories.Handlers.ListCategories;
using Blog.Application.Common.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

/// <summary>
/// Public kategori endpoint'leri.
/// </summary>
[ApiController]
[Route("api/{lang:regex(^tr|en$)}/categories")]
public sealed class PublicCategoriesController : ControllerBase
{
    /// <summary>
    /// Kategorileri listeler.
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
}
