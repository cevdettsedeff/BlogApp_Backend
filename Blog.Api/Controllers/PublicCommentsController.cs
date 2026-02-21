using Blog.Application.Features.Comments.Contracts.CreateComment;
using Blog.Application.Features.Comments.Contracts.ListCommentsByPost;
using Blog.Application.Features.Comments.Contracts.ListMyComments;
using Blog.Application.Features.Comments.Contracts.ListMyPendingComments;
using Blog.Application.Features.Comments.Contracts.ReactComment;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Comments.Handlers.CreateComment;
using Blog.Application.Features.Comments.Handlers.ListCommentsByPost;
using Blog.Application.Features.Comments.Handlers.ListCommentReplies;
using Blog.Application.Features.Comments.Handlers.ListMyComments;
using Blog.Application.Features.Comments.Handlers.ListMyPendingComments;
using Blog.Application.Features.Comments.Handlers.ReactComment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Blog.Api.Options;
using Microsoft.AspNetCore.RateLimiting;

namespace Blog.Api.Controllers;

/// <summary>
/// Public comment endpoints.
/// </summary>
[ApiController]
[Route("api")]
public sealed class PublicCommentsController : ControllerBase
{
    /// <summary>
    /// Create a new comment (guest supported).
    /// </summary>
    [HttpPost("comments")]
    public async Task<ActionResult<CreateCommentResponse>> Create(
        [FromServices] ICreateCommentHandler handler,
        [FromBody] CreateCommentRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// List root comments for a post (paging).
    /// </summary>
    [HttpGet("posts/{postId:guid}/comments")]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> ListByPost(
        [FromServices] IListCommentsByPostHandler handler,
        [FromServices] IOptions<CommentsPagingOptions> pagingOptions,
        [FromRoute] Guid postId,
        [FromQuery] int page = 1,
        [FromQuery] int? pageSize = null,
        CancellationToken ct = default)
    {
        var opt = pagingOptions.Value;
        var size = pageSize.HasValue && pageSize.Value > 0
            ? Math.Min(pageSize.Value, opt.MaxPageSize)
            : opt.DefaultPageSize;

        var safePage = page > 0 ? page : 1;

        return Ok(await handler.Handle(
            new ListCommentsByPostQuery(postId, new PagedRequest(safePage, size)), ct));
    }

    /// <summary>
    /// List replies of a comment (depth 2).
    /// </summary>
    [HttpGet("comments/{commentId:guid}/replies")]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> ListReplies(
        [FromServices] IListCommentRepliesHandler handler,
        [FromRoute] Guid commentId,
        CancellationToken ct)
        => Ok(await handler.Handle(new Blog.Application.Features.Comments.Contracts.ListCommentReplies.ListCommentRepliesQuery(commentId), ct));

    /// <summary>
    /// List current user's comments (Auth).
    /// </summary>
    [HttpGet("comments/mine")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<ActionResult<IReadOnlyList<Blog.Application.Features.Comments.Contracts.ListPendingComments.PendingCommentDto>>> ListMine(
        [FromServices] IListMyCommentsHandler handler,
        [FromServices] IOptions<CommentsPagingOptions> pagingOptions,
        [FromQuery] Guid? postId = null,
        [FromQuery] int page = 1,
        [FromQuery] int? pageSize = null,
        CancellationToken ct = default)
    {
        var opt = pagingOptions.Value;
        var size = pageSize.HasValue && pageSize.Value > 0
            ? Math.Min(pageSize.Value, opt.MaxPageSize)
            : opt.DefaultPageSize;

        var safePage = page > 0 ? page : 1;

        return Ok(await handler.Handle(
            new ListMyCommentsQuery(postId, new PagedRequest(safePage, size)), ct));
    }

    /// <summary>
    /// List current user's pending comments (Auth).
    /// </summary>
    [HttpGet("comments/mine/pending")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public async Task<ActionResult<IReadOnlyList<Blog.Application.Features.Comments.Contracts.ListPendingComments.PendingCommentDto>>> ListMyPending(
        [FromServices] IListMyPendingCommentsHandler handler,
        [FromServices] IOptions<CommentsPagingOptions> pagingOptions,
        [FromQuery] Guid? postId = null,
        [FromQuery] int page = 1,
        [FromQuery] int? pageSize = null,
        CancellationToken ct = default)
    {
        var opt = pagingOptions.Value;
        var size = pageSize.HasValue && pageSize.Value > 0
            ? Math.Min(pageSize.Value, opt.MaxPageSize)
            : opt.DefaultPageSize;

        var safePage = page > 0 ? page : 1;

        return Ok(await handler.Handle(
            new ListMyPendingCommentsQuery(postId, new PagedRequest(safePage, size)), ct));
    }

    /// <summary>
    /// Like a comment (Auth).
    /// </summary>
    [HttpPost("comments/{commentId:guid}/like")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    [EnableRateLimiting("reactions")]
    public async Task<ActionResult<ReactCommentResponse>> Like(
        [FromServices] ILikeCommentHandler handler,
        [FromRoute] Guid commentId,
        CancellationToken ct)
        => Ok(await handler.Handle(commentId, ct));

    /// <summary>
    /// Dislike a comment (Auth).
    /// </summary>
    [HttpPost("comments/{commentId:guid}/dislike")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    [EnableRateLimiting("reactions")]
    public async Task<ActionResult<ReactCommentResponse>> Dislike(
        [FromServices] IDislikeCommentHandler handler,
        [FromRoute] Guid commentId,
        CancellationToken ct)
        => Ok(await handler.Handle(commentId, ct));
}
