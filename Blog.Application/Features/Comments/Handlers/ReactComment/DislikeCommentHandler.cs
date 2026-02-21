using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.ReactComment;
using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.ReactComment;

public sealed class DislikeCommentHandler : IDislikeCommentHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public DislikeCommentHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<ReactCommentResponse> Handle(Guid commentId, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var comment = await _db.Comments.FirstOrDefaultAsync(x => x.Id == commentId, ct);
        if (comment is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.CommentNotFound, "Comment not found.");
        if (comment.Status != CommentStatus.Approved)
            throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.CommentNotApproved, "Comment not approved.");

        var userId = _currentUser.UserId.Value;
        var reaction = await _db.CommentReactions
            .FirstOrDefaultAsync(x => x.CommentId == commentId && x.UserId == userId, ct);

        if (reaction is null)
        {
            _db.CommentReactions.Add(new CommentReaction
            {
                CommentId = commentId,
                UserId = userId,
                Type = CommentReactionType.Dislike
            });
            comment.DislikeCount += 1;
        }
        else if (reaction.Type == CommentReactionType.Like)
        {
            reaction.Type = CommentReactionType.Dislike;
            comment.LikeCount = Math.Max(0, comment.LikeCount - 1);
            comment.DislikeCount += 1;
        }
        else if (reaction.Type == CommentReactionType.Dislike)
        {
            _db.CommentReactions.Remove(reaction);
            comment.DislikeCount = Math.Max(0, comment.DislikeCount - 1);
        }

        await _db.SaveChangesAsync(ct);

        return new ReactCommentResponse(true, comment.LikeCount, comment.DislikeCount);
    }
}
