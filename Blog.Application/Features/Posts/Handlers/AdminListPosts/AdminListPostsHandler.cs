using Blog.Application.Abstractions.Persistence;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Posts.Contracts.AdminListPosts;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.AdminListPosts;

public sealed class AdminListPostsHandler : IAdminListPostsHandler
{
    private readonly IAppDbContext _db;
    public AdminListPostsHandler(IAppDbContext db) => _db = db;

    public async Task<PagedResponse<AdminPostListItemDto>> Handle(AdminListPostsQuery query, CancellationToken ct)
    {
        var page = query.Paging.Page;
        var size = query.Paging.PageSize;

        var q = _db.Posts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.CategorySlug))
        {
            var catSlug = query.CategorySlug.Trim().ToLowerInvariant();
            q = q.Where(p => p.Category.Slug == catSlug);
        }

        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var term = query.Q.Trim();
            q = q.Where(p => p.Title.Contains(term) || p.Summary.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var status = query.Status.Trim();
            q = q.Where(p => p.Status.ToString() == status);
        }

        var total = await q.CountAsync(ct);

        var items = await q
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(p => new AdminPostListItemDto(
                p.Id,
                p.Title,
                p.Slug,
                p.Status.ToString(),
                p.Category.Name,
                p.Author.DisplayName,
                p.CreatedAt,
                p.PublishedAt
            ))
            .ToListAsync(ct);

        return new PagedResponse<AdminPostListItemDto>(items, page, size, total);
    }
}
