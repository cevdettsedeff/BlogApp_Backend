using Blog.Application.Common.Localization;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Posts.Contracts.GetPostBySlug;
using Blog.Application.Features.Posts.Contracts.IncrementPostView;
using Blog.Application.Features.Posts.Contracts.ListPosts;
using Blog.Application.Features.Posts.Handlers.GetPostBySlug;
using Blog.Application.Features.Posts.Handlers.IncrementPostView;
using Blog.Application.Features.Posts.Handlers.ListPosts;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

/// <summary>
/// Public post endpoints.
/// </summary>
[ApiController]
[Route("api/{lang:regex(^tr|en$)}/posts")]
public sealed class PublicPostsController : ControllerBase
{
    /// <summary>
    /// Return post list (paging + filters).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResponse<PostListItemDto>>> List(
        [FromServices] IListPostsHandler handler,
        [FromRoute] string lang,
        [FromQuery] string? categorySlug,
        [FromQuery] string? q,
        [FromQuery] string? tag,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var language = SupportedLanguages.ParseOrDefault(lang);
        var query = new PostListQuery(
            Language: language,
            CategorySlug: categorySlug,
            Q: q,
            Tag: tag,
            Paging: new PagedRequest(page, pageSize)
        );

        var res = await handler.Handle(query, ct);
        return Ok(res);
    }

    /// <summary>
    /// Return post detail by slug.
    /// </summary>
    [HttpGet("{slug}")]
    public async Task<ActionResult<PostDetailDto>> GetBySlug(
        [FromServices] IGetPostBySlugHandler handler,
        [FromRoute] string lang,
        [FromRoute] string slug,
        CancellationToken ct)
    {
        var language = SupportedLanguages.ParseOrDefault(lang);
        var res = await handler.Handle(new GetPostBySlugQuery(slug, language), ct);
        return Ok(res);
    }

    /// <summary>
    /// Increment view count (called after 10s).
    /// </summary>
    [HttpPost("{id:guid}/view")]
    public async Task<ActionResult<IncrementPostViewResponse>> IncrementView(
        [FromServices] IIncrementPostViewHandler handler,
        [FromRoute] Guid id,
        CancellationToken ct)
        => Ok(await handler.Handle(new IncrementPostViewRequest(id), ct));
}
