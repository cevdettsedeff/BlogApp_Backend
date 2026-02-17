using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Categories.Contracts.ListCategories;
using Blog.Application.Features.Categories.Handlers.ListCategories;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Categories.Handlers;

public sealed class ListCategoriesHandler : IListCategoriesHandler
{
    private readonly IAppDbContext _db;

    public ListCategoriesHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<CategoryDto>> Handle(ListCategoriesQuery query, CancellationToken ct)
    {
        var items = await _db.CategoryTranslations
            .AsNoTracking()
            .Where(x => x.Language == query.Language)
            .OrderBy(x => x.Name)
            .Select(x => new CategoryDto(
                x.CategoryId,
                x.Name,
                x.Slug,
                null))
            .ToListAsync(ct);

        return items;
    }
}
