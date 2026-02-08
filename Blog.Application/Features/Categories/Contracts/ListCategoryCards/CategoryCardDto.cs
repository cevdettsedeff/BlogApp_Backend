namespace Blog.Application.Features.Categories.Contracts.ListCategoryCards;

public sealed record CategoryCardDto(
    Guid Id,
    string Name,
    string Slug,
    string? ImageUrl,
    int PublishedPostCount
);
