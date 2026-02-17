using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Categories.Contracts.ListCategoryCards;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Categories.Handlers.ListCategoryCards;

public sealed class ListCategoryCardsHandler : IListCategoryCardsHandler
{
    private readonly IAppDbContext _db;

    public ListCategoryCardsHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategoryCardDto>> Handle(ListCategoryCardsQuery query, CancellationToken ct)
    {
        var language = query.Language;

        var items = await _db.CategoryTranslations
            .AsNoTracking()
            .Where(t => t.Language == language)
            .OrderBy(t => t.Name)
            .Select(t => new CategoryCardDto(
                t.CategoryId,
                t.Name,
                t.Slug,
                null,
                _db.Posts.Count(p =>
                    p.CategoryId == t.CategoryId &&
                    p.Status == PostStatus.Published &&
                    p.Language == language)
            ))
            .ToListAsync(ct);

        return items;
    }
}
