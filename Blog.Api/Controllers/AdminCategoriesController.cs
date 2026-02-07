using Blog.Application.Features.Categories.Contracts.CreateCategory;
using Blog.Application.Features.Categories.Contracts.DeleteCategory;
using Blog.Application.Features.Categories.Contracts.ListCategories;
using Blog.Application.Features.Categories.Contracts.UpdateCategory;
using Blog.Application.Features.Categories.Handlers.CreateCategory;
using Blog.Application.Features.Categories.Handlers.DeleteCategory;
using Blog.Application.Features.Categories.Handlers.ListCategories;
using Blog.Application.Features.Categories.Handlers.UpdateCategory;
using Blog.Application.Common.Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

/// <summary>
/// Admin kategori yönetimi.
/// </summary>
[ApiController]
[Route("api/admin/categories")]
[Authorize(Roles = "Admin")]
public sealed class AdminCategoriesController : ControllerBase
{
    /// <summary>
    /// Kategori oluşturur.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CreateCategoryResponse>> Create(
        [FromServices] ICreateCategoryHandler handler,
        [FromBody] CreateCategoryRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// Kategori günceller.
    /// </summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UpdateCategoryResponse>> Update(
        [FromServices] IUpdateCategoryHandler handler,
        [FromRoute] Guid id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(id, request, ct));

    /// <summary>
    /// Kategori siler.
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeleteCategoryResponse>> Delete(
        [FromServices] IDeleteCategoryHandler handler,
        [FromRoute] Guid id,
        CancellationToken ct)
        => Ok(await handler.Handle(new DeleteCategoryRequest(id), ct));

    /// <summary>
    /// Kategorileri listeler (language zorunlu).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> List(
        [FromServices] IListCategoriesHandler handler,
        [FromQuery] string? language,
        CancellationToken ct)
    {
        if (!SupportedLanguages.TryParse(language, out var lang))
            return BadRequest("language is required and must be 'tr' or 'en'.");

        return Ok(await handler.Handle(new ListCategoriesQuery(lang), ct));
    }
}
