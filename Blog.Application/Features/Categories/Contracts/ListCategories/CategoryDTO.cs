namespace Blog.Application.Features.Categories.Contracts.ListCategories
{
    public sealed record CategoryDto(Guid Id, string Name, string Slug, string? ImageUrl);
}
