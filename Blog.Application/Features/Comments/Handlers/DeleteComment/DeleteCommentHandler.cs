using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.DeleteComment;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.DeleteComment;

public sealed class DeleteCommentHandler : IDeleteCommentHandler
{
    private readonly IAppDbContext _db;
    public DeleteCommentHandler(IAppDbContext db) => _db = db;

    public async Task<DeleteCommentResponse> Handle(DeleteCommentRequest request, CancellationToken ct)
    {
        var comment = await _db.Comments.FirstOrDefaultAsync(x => x.Id == request.CommentId, ct);
        if (comment is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.CommentNotFound, "Comment not found.");

        _db.Comments.Remove(comment); // soft delete
        await _db.SaveChangesAsync(ct);

        return new DeleteCommentResponse(true);
    }
}
