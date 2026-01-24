using Blog.Application.Features.Comments.Contracts.CreateComment;
using Blog.Application.Features.Comments.Contracts.ListCommentsByPost;
using Blog.Application.Features.Comments.Handlers.CreateComment;
using Blog.Application.Features.Comments.Handlers.ListCommentsByPost;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
public sealed class PublicCommentsController : ControllerBase
{
    [HttpPost("api/comments")]
    public async Task<ActionResult<CreateCommentResponse>> Create(
        [FromServices] ICreateCommentHandler handler,
        [FromBody] CreateCommentRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpGet("api/posts/{postId:guid}/comments")]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> ListByPost(
        [FromServices] IListCommentsByPostHandler handler,
        [FromRoute] Guid postId,
        CancellationToken ct)
        => Ok(await handler.Handle(new ListCommentsByPostQuery(postId), ct));
}
