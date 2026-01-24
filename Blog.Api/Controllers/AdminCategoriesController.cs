using Blog.Application.Features.Categories.Contracts.CreateCategory;
using Blog.Application.Features.Categories.Contracts.DeleteCategory;
using Blog.Application.Features.Categories.Contracts.ListCategories;
using Blog.Application.Features.Categories.Contracts.UpdateCategory;
using Blog.Application.Features.Categories.Handlers.CreateCategory;
using Blog.Application.Features.Categories.Handlers.DeleteCategory;
using Blog.Application.Features.Categories.Handlers.ListCategories;
using Blog.Application.Features.Categories.Handlers.UpdateCategory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/admin/categories")]
[Authorize(Roles = "Admin")]
public sealed class AdminCategoriesController : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreateCategoryResponse>> Create(
        [FromServices] ICreateCategoryHandler handler,
        [FromBody] CreateCategoryRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UpdateCategoryResponse>> Update(
        [FromServices] IUpdateCategoryHandler handler,
        [FromRoute] Guid id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeleteCategoryResponse>> Delete(
        [FromServices] IDeleteCategoryHandler handler,
        [FromRoute] Guid id,
        CancellationToken ct)
        => Ok(await handler.Handle(new DeleteCategoryRequest(id), ct));

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> List(
        [FromServices] IListCategoriesHandler handler,
        CancellationToken ct)
        => Ok(await handler.Handle(new ListCategoriesQuery(), ct));
}
