using Blog.Application.Features.Categories.Contracts.ListCategories;

namespace Blog.Application.Features.Categories.Handlers.ListCategories
{
    public interface IListCategoriesHandler
    {
        Task<IReadOnlyList<CategoryDto>> Handle(ListCategoriesQuery query, CancellationToken ct);

    }
}
