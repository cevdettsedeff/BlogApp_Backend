using Blog.Application.Abstractions.Persistence;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Posts.Contracts.ListPosts;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.ListPosts;

public sealed class ListPostsHandler : IListPostsHandler
{
    private readonly IAppDbContext _db;

    public ListPostsHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResponse<PostListItemDto>> Handle(PostListQuery query, CancellationToken ct)
    {
        var page = query.Paging.Page;
        var size = query.Paging.PageSize;

        var q = _db.Posts
            .AsNoTracking()
            .Where(p => p.Status == PostStatus.Published);

        // Category filter
        if (!string.IsNullOrWhiteSpace(query.CategorySlug))
        {
            var categorySlug = query.CategorySlug.Trim().ToLowerInvariant();
            q = q.Where(p => p.Category.Slug == categorySlug);
        }

        // Search filter (başlık/özet)
        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var term = query.Q.Trim();
            q = q.Where(p => p.Title.Contains(term) || p.Summary.Contains(term));
        }

        // Tag filter
        if (!string.IsNullOrWhiteSpace(query.Tag))
        {
            var tagSlug = query.Tag.Trim().ToLowerInvariant();
            q = q.Where(p => p.PostTags.Any(pt => pt.Tag.Slug == tagSlug));
        }

        var total = await q.CountAsync(ct);

        // Sıralama: yeni yayınlanan önce
        var items = await q
            .OrderByDescending(p => p.PublishedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(p => new PostListItemDto(
                p.Id,
                p.Title,
                p.Slug,
                p.Summary,
                p.CoverImageUrl,
                p.Category.Name,
                p.Category.Slug,
                p.Author.DisplayName,
                p.PublishedAt,
                p.ViewCount
            ))
            .ToListAsync(ct);

        return new PagedResponse<PostListItemDto>(items, page, size, total);

    }
}
