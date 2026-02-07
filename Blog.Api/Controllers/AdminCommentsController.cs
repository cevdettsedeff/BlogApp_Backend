using Blog.Application.Common.Contracts.Paging;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Comments.Contracts.DeleteComment;
using Blog.Application.Features.Comments.Contracts.ListPendingComments;
using Blog.Application.Features.Comments.Contracts.ModerateComment;
using Blog.Application.Features.Comments.Handlers.DeleteComment;
using Blog.Application.Features.Comments.Handlers.ListPendingComments;
using Blog.Application.Features.Comments.Handlers.ModerateComment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

/// <summary>
/// Admin yorum moderasyonu.
/// </summary>
[ApiController]
[Route("api/admin/comments")]
[Authorize(Roles = "Admin")]
public sealed class AdminCommentsController : ControllerBase
{
    /// <summary>
    /// Onay bekleyen yorumları listeler.
    /// </summary>
    [HttpGet("pending")]
    public async Task<ActionResult<PagedResponse<PendingCommentDto>>> ListPending(
        [FromServices] IListPendingCommentsHandler handler,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new ListPendingCommentsQuery(new PagedRequest(page, pageSize));
        var res = await handler.Handle(query, ct);
        return Ok(res);
    }

    /// <summary>
    /// Yorum durumunu günceller (Approved/Pending/Spam).
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ModerateCommentResponse>> Moderate(
        [FromServices] IModerateCommentHandler handler,
        [FromRoute] Guid id,
        [FromBody] ModerateCommentBody body,
        CancellationToken ct)
    {
        var req = new ModerateCommentRequest(id, body.Status);
        return Ok(await handler.Handle(req, ct));
    }

    /// <summary>
    /// Yorumu siler.
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeleteCommentResponse>> Delete(
        [FromServices] IDeleteCommentHandler handler,
        [FromRoute] Guid id,
        CancellationToken ct)
        => Ok(await handler.Handle(new DeleteCommentRequest(id), ct));
}

public sealed record ModerateCommentBody(string Status);
