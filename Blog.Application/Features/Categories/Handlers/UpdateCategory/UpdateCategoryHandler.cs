using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Localization;
using Blog.Application.Features.Categories.Contracts.UpdateCategory;
using Blog.Application.Features.Categories.Handlers.UpdateCategory;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Categories.Handlers;

public sealed class UpdateCategoryHandler : IUpdateCategoryHandler
{
    private readonly IAppDbContext _db;

    public UpdateCategoryHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<UpdateCategoryResponse> Handle(Guid id, UpdateCategoryRequest request, CancellationToken ct)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (category is null)
            throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.CategoryNotFound, "Category not found.");

        var language = SupportedLanguages.ParseOrDefault(request.Language);
        var newSlug = request.Slug.Trim().ToLowerInvariant();

        var slugConflict = await _db.CategoryTranslations
            .AnyAsync(x => x.CategoryId != id && x.Language == language && x.Slug == newSlug, ct);
        if (slugConflict)
            throw new Blog.Application.Common.Exceptions.ApiException(409, Blog.Application.Common.Exceptions.ErrorCodes.CategorySlugExists, "Category slug already exists.");

        var translation = await _db.CategoryTranslations
            .FirstOrDefaultAsync(x => x.CategoryId == id && x.Language == language, ct);

        if (translation is null)
        {
            translation = new CategoryTranslation
            {
                CategoryId = id,
                Language = language
            };
            _db.CategoryTranslations.Add(translation);
        }

        translation.Name = request.Name.Trim();
        translation.Slug = newSlug;
        category.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();

        await _db.SaveChangesAsync(ct);

        return new UpdateCategoryResponse(category.Id);
    }
}
