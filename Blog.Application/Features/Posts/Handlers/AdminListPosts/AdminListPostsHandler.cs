using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Localization;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Posts.Contracts.AdminListPosts;
using Blog.Domain.Enums;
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

        var languageFilter = SupportedLanguages.TryParse(query.Language, out var lang)
            ? lang
            : (LanguageCode?)null;

        if (languageFilter.HasValue)
        {
            q = q.Where(p => p.Language == languageFilter.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.CategorySlug))
        {
            var catSlug = query.CategorySlug.Trim().ToLowerInvariant();
            if (languageFilter.HasValue)
            {
                q = q.Where(p => p.Category.Translations
                    .Any(t => t.Language == languageFilter.Value && t.Slug == catSlug));
            }
            else
            {
                q = q.Where(p => p.Category.Translations.Any(t => t.Slug == catSlug));
            }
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

        if (query.AuthorUserId.HasValue)
        {
            var authorUserId = query.AuthorUserId.Value;
            q = q.Where(p => p.Author.UserId == authorUserId);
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
                SupportedLanguages.ToCode(p.Language),
                p.Status.ToString(),
                p.Category.Translations
                    .Where(t => t.Language == (languageFilter ?? SupportedLanguages.Default))
                    .Select(t => t.Name)
                    .FirstOrDefault() ?? string.Empty,
                p.Author.DisplayName,
                p.CreatedAt,
                p.PublishedAt
            ))
            .ToListAsync(ct);

        return new PagedResponse<AdminPostListItemDto>(items, page, size, total);
    }
}
