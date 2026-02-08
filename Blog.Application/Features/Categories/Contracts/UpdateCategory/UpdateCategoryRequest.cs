namespace Blog.Application.Features.Categories.Contracts.UpdateCategory
{
    public sealed record UpdateCategoryRequest(
        string Name,
        string Slug,
        string Language,
        string? ImageUrl = null
    );
}
