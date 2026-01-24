using Blog.Application.Features.Categories.Contracts.UpdateCategory;

namespace Blog.Application.Features.Categories.Handlers.UpdateCategory
{
    public interface IUpdateCategoryHandler
    {
        Task<UpdateCategoryResponse> Handle(Guid id, UpdateCategoryRequest request, CancellationToken ct);
    }
}
