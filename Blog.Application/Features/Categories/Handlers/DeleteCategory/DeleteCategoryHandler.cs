using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Categories.Contracts.DeleteCategory;
using Blog.Application.Features.Categories.Handlers.DeleteCategory;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Categories.Handlers;
public sealed class DeleteCategoryHandler : IDeleteCategoryHandler
{
    private readonly IAppDbContext _db;

    public DeleteCategoryHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<DeleteCategoryResponse> Handle(DeleteCategoryRequest request, CancellationToken ct)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (category is null)
            throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.CategoryNotFound, "Category not found.");

        // (Opsiyonel) Category'de post varsa silmeyi engelle
        var hasPosts = await _db.Posts.AnyAsync(x => x.CategoryId == request.Id, ct);
        if (hasPosts)
            throw new Blog.Application.Common.Exceptions.ApiException(409, Blog.Application.Common.Exceptions.ErrorCodes.CategoryHasPosts, "Cannot delete category that has posts.");

        _db.Categories.Remove(category); // SaveChanges intercept -> soft delete
        await _db.SaveChangesAsync(ct);

        return new DeleteCategoryResponse(true);
    }
}
