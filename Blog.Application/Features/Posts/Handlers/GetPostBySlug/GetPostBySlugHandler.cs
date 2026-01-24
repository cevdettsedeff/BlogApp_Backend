using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Exceptions;
using Blog.Application.Features.Posts.Contracts.GetPostBySlug;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.GetPostBySlug;

public sealed class GetPostBySlugHandler : IGetPostBySlugHandler
{
    private readonly IAppDbContext _db;

    public GetPostBySlugHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<PostDetailDto> Handle(GetPostBySlugQuery query, CancellationToken ct)
    {
        var slug = query.Slug.Trim().ToLowerInvariant();

        // Track: ViewCount artıracağız
        var post = await _db.Posts
            .Include(p => p.Category)
            .Include(p => p.Author)
            .Include(p => p.PostTags).ThenInclude(pt => pt.Tag)
            .FirstOrDefaultAsync(p => p.Slug == slug && p.Status == PostStatus.Published, ct);

        if (post is null)
            throw new NotFoundException("Post not found.");

        post.ViewCount += 1;
        await _db.SaveChangesAsync(ct);

        var tagSlugs = post.PostTags
            .Select(x => x.Tag.Slug)
            .Distinct()
            .ToList();

        // Related posts: Öncelik aynı tag, yoksa aynı category
        // - kendisini hariç tut
        // - published only
        // - en yeni yayınlananlar
        const int relatedTake = 6;

        var relatedQuery = _db.Posts
            .AsNoTracking()
            .Where(p => p.Status == PostStatus.Published && p.Id != post.Id);

        // Tag varsa: aynı tag'lerden en az birini taşıyanlar
        if (tagSlugs.Count > 0)
        {
            relatedQuery = relatedQuery
                .Where(p => p.PostTags.Any(pt => tagSlugs.Contains(pt.Tag.Slug)));
        }
        else
        {
            // Tag yoksa aynı category
            relatedQuery = relatedQuery
                .Where(p => p.CategoryId == post.CategoryId);
        }

        var related = await relatedQuery
            .OrderByDescending(p => p.PublishedAt)
            .Take(relatedTake)
            .Select(p => new RelatedPostDto(
                p.Id,
                p.Title,
                p.Slug,
                p.CoverImageUrl,
                p.Category.Slug,
                p.PublishedAt
            ))
            .ToListAsync(ct);

        // Eğer tag filtresiyle 0 geldiyse fallback: aynı category’den doldur
        if (related.Count == 0)
        {
            related = await _db.Posts
                .AsNoTracking()
                .Where(p =>
                    p.Status == PostStatus.Published &&
                    p.Id != post.Id &&
                    p.CategoryId == post.CategoryId)
                .OrderByDescending(p => p.PublishedAt)
                .Take(relatedTake)
                .Select(p => new RelatedPostDto(
                    p.Id,
                    p.Title,
                    p.Slug,
                    p.CoverImageUrl,
                    p.Category.Slug,
                    p.PublishedAt
                ))
                .ToListAsync(ct);
        }

        return new PostDetailDto(
            post.Id,
            post.Title,
            post.Slug,
            post.Summary,
            post.Content,
            post.CoverImageUrl,
            post.Category.Name,
            post.Category.Slug,
            post.Author.DisplayName,
            post.PublishedAt,
            post.ViewCount,
            tagSlugs.OrderBy(x => x).ToList(),
            related
        );
    }
}
