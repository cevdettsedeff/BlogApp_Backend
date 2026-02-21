using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Exceptions;
using Blog.Application.Common.Localization;
using Blog.Application.Features.Posts.Contracts.GetPostBySlug;
using Blog.Domain.Entities;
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
        var language = query.Language;

        var post = await _db.Posts
            .Include(p => p.Author)
            .Include(p => p.PostTags)
                .ThenInclude(pt => pt.Tag)
                .ThenInclude(t => t.Translations)
            .FirstOrDefaultAsync(
                p => p.Slug == slug && p.Language == language && p.Status == PostStatus.Published,
                ct);

        if (post is null)
            throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.PostNotFound, "Post not found.");

        var categoryTranslations = await _db.CategoryTranslations
            .AsNoTracking()
            .Where(t => t.CategoryId == post.CategoryId)
            .ToListAsync(ct);

        var categoryTranslation = PickTranslation(categoryTranslations, language);

        var tagSlugs = post.PostTags
            .Select(pt => PickTranslation(pt.Tag.Translations, language)?.Slug)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s!)
            .Distinct()
            .ToList();

        const int relatedTake = 6;

        var relatedQuery = _db.Posts
            .AsNoTracking()
            .Where(p =>
                p.Status == PostStatus.Published &&
                p.Language == language &&
                p.Id != post.Id);

        if (tagSlugs.Count > 0)
        {
            relatedQuery = relatedQuery
                .Where(p => p.PostTags.Any(pt =>
                    pt.Tag.Translations.Any(t => t.Language == language && tagSlugs.Contains(t.Slug))));
        }
        else
        {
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
                _db.CategoryTranslations
                    .Where(t => t.CategoryId == p.CategoryId)
                    .Where(t => t.Language == language)
                    .Select(t => t.Slug)
                    .FirstOrDefault() ?? string.Empty,
                p.PublishedAt
            ))
            .ToListAsync(ct);

        if (related.Count == 0)
        {
            related = await _db.Posts
                .AsNoTracking()
                .Where(p =>
                    p.Status == PostStatus.Published &&
                    p.Language == language &&
                    p.Id != post.Id &&
                    p.CategoryId == post.CategoryId)
                .OrderByDescending(p => p.PublishedAt)
                .Take(relatedTake)
                .Select(p => new RelatedPostDto(
                    p.Id,
                    p.Title,
                    p.Slug,
                    p.CoverImageUrl,
                    _db.CategoryTranslations
                        .Where(t => t.CategoryId == p.CategoryId)
                        .Where(t => t.Language == language)
                        .Select(t => t.Slug)
                        .FirstOrDefault() ?? string.Empty,
                    p.PublishedAt
                ))
                .ToListAsync(ct);
        }

        var readingTimeMinutes = CalculateReadingTimeMinutes(post.Content);

        return new PostDetailDto(
            post.Id,
            post.Title,
            post.Slug,
            post.Summary,
            post.Content,
            post.CoverImageUrl,
            categoryTranslation?.Name ?? string.Empty,
            categoryTranslation?.Slug ?? string.Empty,
            post.Author?.DisplayName ?? string.Empty,
            post.PublishedAt,
            post.ViewCount,
            readingTimeMinutes,
            tagSlugs.OrderBy(x => x).ToList(),
            related
        );
    }

    private static int CalculateReadingTimeMinutes(string? content)
    {
        if (string.IsNullOrWhiteSpace(content)) return 0;
        var wordCount = content
            .Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Length;
        return Math.Max(1, (int)Math.Ceiling(wordCount / 200.0));
    }

    private static CategoryTranslation? PickTranslation(
        IEnumerable<CategoryTranslation> translations,
        LanguageCode language)
        => translations.FirstOrDefault(t => t.Language == language)
           ?? translations.FirstOrDefault(t => t.Language == SupportedLanguages.Default);

    private static TagTranslation? PickTranslation(
        IEnumerable<TagTranslation> translations,
        LanguageCode language)
        => translations.FirstOrDefault(t => t.Language == language)
           ?? translations.FirstOrDefault(t => t.Language == SupportedLanguages.Default);
}
