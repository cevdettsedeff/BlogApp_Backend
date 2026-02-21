using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.CreateComment;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.CreateComment;

public sealed class CreateCommentHandler : ICreateCommentHandler
{
    private readonly IAppDbContext _db;
    public CreateCommentHandler(IAppDbContext db) => _db = db;

    public async Task<CreateCommentResponse> Handle(CreateCommentRequest request, CancellationToken ct)
    {
        // post var mı?
        var postExists = await _db.Posts.AnyAsync(x => x.Id == request.PostId, ct);
        if (!postExists) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.PostNotFound, "Post not found.");

        // loginli ise user var mı?
        if (request.UserId.HasValue)
        {
            var userExists = await _db.Users.AnyAsync(x => x.Id == request.UserId.Value, ct);
            if (!userExists) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.UserNotFound, "User not found.");
        }

        Comment? parent = null;
        if (request.ParentCommentId.HasValue)
        {
            parent = await _db.Comments.FirstOrDefaultAsync(x => x.Id == request.ParentCommentId.Value, ct);
            if (parent is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.ParentCommentNotFound, "Parent comment not found.");
            if (parent.PostId != request.PostId) throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.ParentCommentPostMismatch, "Parent comment belongs to another post.");

            if (parent.ParentCommentId.HasValue)
            {
                var parentOfParentIsReply = await _db.Comments.AnyAsync(
                    x => x.Id == parent.ParentCommentId.Value && x.ParentCommentId != null,
                    ct);
                if (parentOfParentIsReply)
                    throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.ReplyDepthLimitExceeded, "Reply depth limit exceeded.");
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

        return new CreateCommentResponse(comment.Id);
    }
}
