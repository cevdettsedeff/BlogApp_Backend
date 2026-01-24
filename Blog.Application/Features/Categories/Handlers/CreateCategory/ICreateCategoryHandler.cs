using Blog.Application.Features.Categories.Contracts.CreateCategory;

namespace Blog.Application.Features.Categories.Handlers.CreateCategory
{
    public interface ICreateCategoryHandler
    {
        Task<CreateCategoryResponse> Handle(CreateCategoryRequest request, CancellationToken ct);
    }
}
