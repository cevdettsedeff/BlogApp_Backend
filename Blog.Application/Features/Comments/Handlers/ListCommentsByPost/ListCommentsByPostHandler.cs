using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.ListCommentsByPost;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.ListCommentsByPost;

public sealed class ListCommentsByPostHandler : IListCommentsByPostHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    public ListCommentsByPostHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<CommentDto>> Handle(ListCommentsByPostQuery query, CancellationToken ct)
    {
        var page = query.Paging.Page;
        var size = query.Paging.PageSize;

        var comments = await _db.Comments.AsNoTracking()
            .Where(c =>
                c.PostId == query.PostId &&
                c.Status == Blog.Domain.Enums.CommentStatus.Approved &&
                c.ParentCommentId == null)
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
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

        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null || comments.Count == 0)
            return comments;

        var ids = comments.Select(x => x.Id).ToList();
        var userId = _currentUser.UserId.Value;

        var reactions = await _db.CommentReactions.AsNoTracking()
            .Where(r => r.UserId == userId && ids.Contains(r.CommentId))
            .ToDictionaryAsync(r => r.CommentId, r => r.Type.ToString(), ct);

        return comments
            .Select(c =>
                c with { UserReaction = reactions.TryGetValue(c.Id, out var type) ? type : null })
            .ToList();
    }
}
