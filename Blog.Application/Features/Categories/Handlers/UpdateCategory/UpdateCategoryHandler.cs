using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Categories.Contracts.UpdateCategory;
using Blog.Application.Features.Categories.Handlers.UpdateCategory;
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
            throw new InvalidOperationException("Category not found.");

        var newSlug = request.Slug.Trim().ToLowerInvariant();

        var slugConflict = await _db.Categories.AnyAsync(x => x.Id != id && x.Slug == newSlug, ct);
        if (slugConflict)
            throw new InvalidOperationException("Category slug already exists.");

        category.Name = request.Name.Trim();
        category.Slug = newSlug;

        await _db.SaveChangesAsync(ct);

        return new UpdateCategoryResponse(category.Id);
    }
}
