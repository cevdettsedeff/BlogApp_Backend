using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Categories.Contracts.ListCategories;
using Blog.Application.Features.Categories.Handlers.GetCategoryBySlug;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Categories.Handlers;

public sealed class GetCategoryBySlugHandler : IGetCategoryBySlugHandler
{
    private readonly IAppDbContext _db;

    public GetCategoryBySlugHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<CategoryDto> Handle(string slug, LanguageCode language, CancellationToken ct)
    {
        var s = slug.Trim().ToLowerInvariant();

        var category = await _db.CategoryTranslations
            .AsNoTracking()
            .Where(x => x.Language == language && x.Slug == s)
            .Select(x => new CategoryDto(
                x.CategoryId,
                x.Name,
                x.Slug,
                null))
            .FirstOrDefaultAsync(ct);

        if (category is null)
            throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.CategoryNotFound, "Category not found.");

        return category;
    }
}
