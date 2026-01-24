using Blog.Application.Features.Categories.Contracts.ListCategories;
using Blog.Application.Features.Categories.Handlers;
using Blog.Application.Features.Categories.Handlers.GetCategoryBySlug;
using Blog.Application.Features.Categories.Handlers.ListCategories;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class PublicCategoriesController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> List(
        [FromServices] IListCategoriesHandler handler,
        CancellationToken ct)
    {
        var res = await handler.Handle(new ListCategoriesQuery(), ct);
        return Ok(res);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<CategoryDto>> GetBySlug(
        [FromServices] IGetCategoryBySlugHandler handler,
        [FromRoute] string slug,
        CancellationToken ct)
    {
        var res = await handler.Handle(slug, ct);
        return Ok(res);
    }
}
