using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Categories.Contracts.ListCategories;
using Blog.Application.Features.Categories.Handlers.GetCategoryBySlug;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Categories.Handlers;



public sealed class GetCategoryBySlugHandler : IGetCategoryBySlugHandler
{
    private readonly IAppDbContext _db;

    public GetCategoryBySlugHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<CategoryDto> Handle(string slug, CancellationToken ct)
    {
        var s = slug.Trim().ToLowerInvariant();

        var category = await _db.Categories
            .AsNoTracking()
            .Where(x => x.Slug == s)
            .Select(x => new CategoryDto(x.Id, x.Name, x.Slug))
            .FirstOrDefaultAsync(ct);

        if (category is null)
            throw new InvalidOperationException("Category not found.");

        return category;
    }
}
