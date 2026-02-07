using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Posts.Contracts.AdminListPosts;
using Blog.Application.Features.Posts.Contracts.CreatePost;
using Blog.Application.Features.Posts.Contracts.DeletePost;
using Blog.Application.Features.Posts.Contracts.GetPostById;
using Blog.Application.Features.Posts.Contracts.UpdatePost;
using Blog.Application.Features.Posts.Handlers.AdminListPosts;
using Blog.Application.Features.Posts.Handlers.CreatePost;
using Blog.Application.Features.Posts.Handlers.DeletePost;
using Blog.Application.Features.Posts.Handlers.GetPostById;
using Blog.Application.Features.Posts.Handlers.UpdatePost;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

/// <summary>
/// Admin post yönetimi.
/// </summary>
[ApiController]
[Route("api/admin/posts")]
public sealed class AdminPostsController : ControllerBase
{
    /// <summary>
    /// Yeni post oluşturur.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Author")]
    public async Task<ActionResult<CreatePostResponse>> Create(
        [FromServices] ICreatePostHandler handler,
        [FromBody] CreatePostRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// Post günceller.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Author")]
    public async Task<ActionResult<UpdatePostResponse>> Update(
        [FromServices] IUpdatePostHandler handler,
        [FromRoute] Guid id,
        [FromBody] UpdatePostRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(id, request, ct));

    /// <summary>
    /// Post siler (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,Author")]
    public async Task<ActionResult<DeletePostResponse>> Delete(
        [FromServices] IDeletePostHandler handler,
        [FromRoute] Guid id,
        CancellationToken ct)
        => Ok(await handler.Handle(new DeletePostRequest(id), ct));


    /// <summary>
    /// Admin post listesi döner (language zorunlu).
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PagedResponse<AdminPostListItemDto>>> AdminList(
    [FromServices] IAdminListPostsHandler handler,
    [FromQuery] string? q,
    [FromQuery] string? categorySlug,
    [FromQuery] string? status,
    [FromQuery] string? language,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20,
    CancellationToken ct = default)
    {
        if (!Blog.Application.Common.Localization.SupportedLanguages.TryParse(language, out _))
            return BadRequest("language is required and must be 'tr' or 'en'.");

        var query = new AdminListPostsQuery(
            Q: q,
            CategorySlug: categorySlug,
            Status: status,
            Language: language,
            Paging: new PagedRequest(page, pageSize)
        );

        var res = await handler.Handle(query, ct);
        return Ok(res);
    }

    /// <summary>
    /// Post detayını getirir.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Author")]
    public async Task<ActionResult<AdminPostDetailDto>> GetById(
        [FromServices] IGetPostByIdHandler handler,
        [FromRoute] Guid id,
        CancellationToken ct)
    {
        var res = await handler.Handle(new GetPostByIdQuery(id), ct);
        return Ok(res);
    }

}
