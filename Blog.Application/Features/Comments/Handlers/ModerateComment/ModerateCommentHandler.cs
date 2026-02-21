using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.ModerateComment;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.ModerateComment;

public sealed class ModerateCommentHandler : IModerateCommentHandler
{
    private readonly IAppDbContext _db;
    public ModerateCommentHandler(IAppDbContext db) => _db = db;

    public async Task<ModerateCommentResponse> Handle(ModerateCommentRequest request, CancellationToken ct)
    {
        var comment = await _db.Comments.FirstOrDefaultAsync(x => x.Id == request.CommentId, ct);
        if (comment is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.CommentNotFound, "Comment not found.");

        comment.Status = request.Status switch
        {
            "Pending" => Blog.Domain.Enums.CommentStatus.Pending,
            "Approved" => Blog.Domain.Enums.CommentStatus.Approved,
            "Spam" => Blog.Domain.Enums.CommentStatus.Spam,
            _ => throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.InvalidStatus, "Invalid status.")
        };

        await _db.SaveChangesAsync(ct);
        return new ModerateCommentResponse(true);
    }
}
