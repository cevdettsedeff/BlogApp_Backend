using Blog.Application.Features.Categories.Contracts.ListCategories;

namespace Blog.Application.Features.Categories.Handlers.GetCategoryBySlug
{
    public interface IGetCategoryBySlugHandler
    {
        Task<CategoryDto> Handle(string slug, Blog.Domain.Enums.LanguageCode language, CancellationToken ct);
    }
}
