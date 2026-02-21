using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Localization;
using Blog.Application.Features.Categories.Contracts.CreateCategory;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Categories.Handlers.CreateCategory;

public sealed class CreateCategoryHandler : ICreateCategoryHandler
{
    private readonly IAppDbContext _db;

    public CreateCategoryHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<CreateCategoryResponse> Handle(CreateCategoryRequest request, CancellationToken ct)
    {
        var slug = request.Slug.Trim().ToLowerInvariant();
        var language = SupportedLanguages.ParseOrDefault(request.Language);

        var exists = await _db.CategoryTranslations
            .AnyAsync(x => x.Language == language && x.Slug == slug, ct);
        if (exists)
            throw new Blog.Application.Common.Exceptions.ApiException(409, Blog.Application.Common.Exceptions.ErrorCodes.CategorySlugExists, "Category slug already exists.");

        var category = new Category
        {
            ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim()
        };

        var translation = new CategoryTranslation
        {
            Category = category,
            Language = language,
            Name = request.Name.Trim(),
            Slug = slug
        };

        _db.Categories.Add(category);
        _db.CategoryTranslations.Add(translation);
        await _db.SaveChangesAsync(ct);

        return new CreateCategoryResponse(category.Id);
    }
}
