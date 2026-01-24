using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.ListCommentsByPost;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.ListCommentsByPost;

public sealed class ListCommentsByPostHandler : IListCommentsByPostHandler
{
    private readonly IAppDbContext _db;
    public ListCommentsByPostHandler(IAppDbContext db) => _db = db;

    public async Task<IReadOnlyList<CommentDto>> Handle(ListCommentsByPostQuery query, CancellationToken ct)
        => await _db.Comments.AsNoTracking()
            .Where(c => c.PostId == query.PostId && c.Status == Blog.Domain.Enums.CommentStatus.Approved)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CommentDto(
                c.Id,
                c.PostId,
                c.Content,
                c.Status.ToString(),
                c.User != null ? c.User.DisplayName : null,
                c.GuestName,
                c.CreatedAt
            ))
            .ToListAsync(ct);
}
