using Blog.Application.Abstractions.Notifications;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.CreateComment;
using Blog.Application.Features.Comments.Contracts.Realtime;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.CreateComment;

public sealed class CreateCommentHandler : ICreateCommentHandler
{
    private readonly IAppDbContext _db;
    private readonly IRealtimeNotifier _notifier;

    public CreateCommentHandler(IAppDbContext db, IRealtimeNotifier notifier)
    {
        _db = db;
        _notifier = notifier;
    }

    public async Task<CreateCommentResponse> Handle(CreateCommentRequest request, CancellationToken ct)
    {
        var post = await _db.Posts
            .AsNoTracking()
            .Where(x => x.Id == request.PostId)
            .Select(x => new { x.Id, x.Title })
            .FirstOrDefaultAsync(ct);
        if (post is null)
            throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.PostNotFound, "Post not found.");

        if (request.UserId.HasValue)
        {
            var userExists = await _db.Users.AnyAsync(x => x.Id == request.UserId.Value, ct);
            if (!userExists)
                throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.UserNotFound, "User not found.");
        }

        Comment? parent = null;
        if (request.ParentCommentId.HasValue)
        {
            parent = await _db.Comments.FirstOrDefaultAsync(x => x.Id == request.ParentCommentId.Value, ct);
            if (parent is null)
                throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.ParentCommentNotFound, "Parent comment not found.");
            if (parent.PostId != request.PostId)
                throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.ParentCommentPostMismatch, "Parent comment belongs to another post.");

            if (parent.ParentCommentId.HasValue)
            {
                var parentOfParentIsReply = await _db.Comments.AnyAsync(
                    x => x.Id == parent.ParentCommentId.Value && x.ParentCommentId != null,
                    ct);
                if (parentOfParentIsReply)
                {
                    throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.ReplyDepthLimitExceeded, "Reply depth limit exceeded.");
                }
            }
        }

        var comment = new Comment
        {
            PostId = request.PostId,
            Content = request.Content.Trim(),
            UserId = request.UserId,
            GuestName = request.GuestName?.Trim(),
            GuestEmail = request.GuestEmail?.Trim().ToLowerInvariant(),
            Status = Blog.Domain.Enums.CommentStatus.Pending,
            ParentCommentId = parent?.Id
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync(ct);

        string? userDisplayName = null;
        if (request.UserId.HasValue)
        {
            userDisplayName = await _db.Users
                .AsNoTracking()
                .Where(x => x.Id == request.UserId.Value)
                .Select(x => x.DisplayName)
                .FirstOrDefaultAsync(ct);
        }

        await _notifier.NotifyCommentCreatedAsync(
            new CommentCreatedNotification(
                comment.Id,
                comment.PostId,
                post.Title ?? string.Empty,
                userDisplayName,
                comment.GuestName,
                comment.CreatedAt),
            ct);

        return new CreateCommentResponse(comment.Id);
    }
}
