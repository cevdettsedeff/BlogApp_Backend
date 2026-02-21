using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.ListCommentReplies;
using Blog.Application.Features.Comments.Contracts.ListCommentsByPost;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.ListCommentReplies;

public sealed class ListCommentRepliesHandler : IListCommentRepliesHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    public ListCommentRepliesHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<CommentDto>> Handle(ListCommentRepliesQuery query, CancellationToken ct)
    {
        var parent = await _db.Comments.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == query.CommentId, ct);
        if (parent is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.CommentNotFound, "Comment not found.");
        if (parent.Status != CommentStatus.Approved) throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.CommentNotApproved, "Comment not approved.");

        var directReplies = await _db.Comments.AsNoTracking()
            .Where(c =>
                c.Status == CommentStatus.Approved &&
                c.ParentCommentId == parent.Id)
            .Select(c => new CommentDto(
                c.Id,
                c.PostId,
                c.ParentCommentId,
                c.Content,
                c.Status.ToString(),
                c.User != null ? c.User.DisplayName : null,
                c.GuestName,
                c.CreatedAt,
                c.LikeCount,
                c.DislikeCount,
                null,
                Array.Empty<CommentDto>()
            ))
            .ToListAsync(ct);

        if (directReplies.Count == 0) return directReplies;

        var directIds = directReplies.Select(x => x.Id).ToList();

        var grandReplies = await _db.Comments.AsNoTracking()
            .Where(c =>
                c.Status == CommentStatus.Approved &&
                c.ParentCommentId != null &&
                directIds.Contains(c.ParentCommentId.Value))
            .Select(c => new CommentDto(
                c.Id,
                c.PostId,
                c.ParentCommentId,
                c.Content,
                c.Status.ToString(),
                c.User != null ? c.User.DisplayName : null,
                c.GuestName,
                c.CreatedAt,
                c.LikeCount,
                c.DislikeCount,
                null,
                Array.Empty<CommentDto>()
            ))
            .ToListAsync(ct);

        if (_currentUser.IsAuthenticated && _currentUser.UserId is not null)
        {
            var userId = _currentUser.UserId.Value;
            var ids = directReplies.Select(x => x.Id).Concat(grandReplies.Select(x => x.Id)).ToList();

            var reactions = await _db.CommentReactions.AsNoTracking()
                .Where(r => r.UserId == userId && ids.Contains(r.CommentId))
                .ToDictionaryAsync(r => r.CommentId, r => r.Type.ToString(), ct);

            directReplies = directReplies
                .Select(c => c with { UserReaction = reactions.TryGetValue(c.Id, out var type) ? type : null })
                .ToList();

            grandReplies = grandReplies
                .Select(c => c with { UserReaction = reactions.TryGetValue(c.Id, out var type) ? type : null })
                .ToList();
        }

        var byParent = grandReplies
            .GroupBy(x => x.ParentCommentId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(y => y.CreatedAt).ToList());

        var result = directReplies
            .OrderByDescending(x => x.CreatedAt)
            .Select(x =>
                x with { Replies = byParent.TryGetValue(x.Id, out var g) ? g : Array.Empty<CommentDto>() })
            .ToList();

        return result;
    }
}
