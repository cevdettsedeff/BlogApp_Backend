using Blog.Application.Abstractions.Auth;
using Blog.Application.Common.Localization;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Posts.Contracts.AuthorListPosts;
using Blog.Application.Features.Posts.Contracts.AdminListPosts;
using Blog.Application.Features.Posts.Handlers.AdminListPosts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

/// <summary>
/// Yazarın kendi postları.
/// </summary>
[ApiController]
[Route("api/author/posts")]
[Authorize(Roles = "Author")]
public sealed class AuthorPostsController : ControllerBase
{
    /// <summary>
    /// Yazarın kendi postlarını listeler (language zorunlu).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResponse<AuthorPostListItemDto>>> List(
        [FromServices] IAdminListPostsHandler handler,
        [FromServices] ICurrentUser currentUser,
        [FromQuery] string? q,
        [FromQuery] string? categorySlug,
        [FromQuery] string? status,
        [FromQuery] string? language,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (!SupportedLanguages.TryParse(language, out _))
            return BadRequest("language is required and must be 'tr' or 'en'.");

        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("Login required.");

        var query = new AdminListPostsQuery(
            Q: q,
            CategorySlug: categorySlug,
            Status: status,
            Language: language,
            Paging: new PagedRequest(page, pageSize),
            AuthorUserId: userId
        );

        var res = await handler.Handle(query, ct);

        var items = res.Items
            .Select(x => new AuthorPostListItemDto(
                x.Id,
                x.Title,
                x.Slug,
                x.Language,
                x.Status,
                x.CategoryName,
                x.CreatedAt,
                x.PublishedAt
            ))
            .ToList();

        return Ok(new PagedResponse<AuthorPostListItemDto>(items, res.Page, res.PageSize, res.TotalCount));
    }
}
