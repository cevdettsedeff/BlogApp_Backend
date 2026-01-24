using Blog.Application.Features.Categories.Contracts.DeleteCategory;

namespace Blog.Application.Features.Categories.Handlers.DeleteCategory
{
    public interface IDeleteCategoryHandler
    {
        Task<DeleteCategoryResponse> Handle(DeleteCategoryRequest request, CancellationToken ct);
    }

}
