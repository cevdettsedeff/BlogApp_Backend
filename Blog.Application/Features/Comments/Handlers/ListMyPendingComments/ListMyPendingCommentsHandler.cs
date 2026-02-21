using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.ListMyPendingComments;
using Blog.Application.Features.Comments.Contracts.ListPendingComments;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.ListMyPendingComments;

public sealed class ListMyPendingCommentsHandler : IListMyPendingCommentsHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public ListMyPendingCommentsHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<PendingCommentDto>> Handle(ListMyPendingCommentsQuery query, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var userId = _currentUser.UserId.Value;
        var page = query.Paging.Page;
        var size = query.Paging.PageSize;

        var baseQuery = _db.Comments.AsNoTracking()
            .Where(c => c.Status == CommentStatus.Pending && c.UserId == userId);

        if (query.PostId.HasValue)
            baseQuery = baseQuery.Where(c => c.PostId == query.PostId.Value);

        var items = await baseQuery
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(c => new PendingCommentDto(
                c.Id,
                c.PostId,
                c.Post.Slug,
                c.ParentCommentId,
                c.Post.Title ?? string.Empty,
                c.Content,
                c.User != null ? c.User.DisplayName : null,
                c.GuestName,
                c.Status.ToString(),
                c.CreatedAt,
                c.LikeCount,
                c.DislikeCount
            ))
            .ToListAsync(ct);

        return items;
    }
}
