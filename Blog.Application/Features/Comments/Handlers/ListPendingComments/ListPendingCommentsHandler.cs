using Blog.Application.Abstractions.Persistence;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Comments.Contracts.ListPendingComments;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.ListPendingComments;

public sealed class ListPendingCommentsHandler : IListPendingCommentsHandler
{
    private readonly IAppDbContext _db;
    public ListPendingCommentsHandler(IAppDbContext db) => _db = db;

    public async Task<PagedResponse<PendingCommentDto>> Handle(ListPendingCommentsQuery query, CancellationToken ct)
    {
        var page = query.Paging.Page;
        var size = query.Paging.PageSize;

        var baseQ = _db.Comments.AsNoTracking()
            .Where(c => c.Status == Blog.Domain.Enums.CommentStatus.Pending);

        var total = await baseQ.CountAsync(ct);

        var items = await baseQ
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(c => new PendingCommentDto(
                c.Id,
                c.PostId,
                c.Post.Slug,
                c.ParentCommentId,
                c.Post.Title,
                c.Content,
                c.User != null ? c.User.DisplayName : null,
                c.GuestName,
                c.Status.ToString(),
                c.CreatedAt,
                c.LikeCount,
                c.DislikeCount
            ))
            .ToListAsync(ct);

        return new PagedResponse<PendingCommentDto>(items, page, size, total);
    }
}
