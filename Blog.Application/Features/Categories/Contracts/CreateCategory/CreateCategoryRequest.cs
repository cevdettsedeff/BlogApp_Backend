namespace Blog.Application.Features.Categories.Contracts.CreateCategory
{
    public sealed record CreateCategoryRequest(
        string Name,
        string Slug,
        string Language,
        string? ImageUrl = null
    );
}
