using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Posts.Contracts.GetPostBySlug;
using Blog.Application.Features.Posts.Contracts.ListPosts;
using Blog.Application.Features.Posts.Handlers.GetPostBySlug;
using Blog.Application.Features.Posts.Handlers.ListPosts;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/posts")]
public sealed class PublicPostsController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<PostListItemDto>>> List(
        [FromServices] IListPostsHandler handler,
        [FromQuery] string? categorySlug,
        [FromQuery] string? q,
        [FromQuery] string? tag,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var query = new PostListQuery(
            CategorySlug: categorySlug,
            Q: q,
            Tag: tag,
            Paging: new PagedRequest(page, pageSize)
        );

        var res = await handler.Handle(query, ct);
        return Ok(res);
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<PostDetailDto>> GetBySlug(
        [FromServices] IGetPostBySlugHandler handler,
        [FromRoute] string slug,
        CancellationToken ct)
    {
        var res = await handler.Handle(new GetPostBySlugQuery(slug), ct);
        return Ok(res);
    }
}
