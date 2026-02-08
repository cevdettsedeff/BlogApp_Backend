using Blog.Application.Features.Categories.Contracts.ListCategoryCards;

namespace Blog.Application.Features.Categories.Handlers.ListCategoryCards;

public interface IListCategoryCardsHandler
{
    Task<IReadOnlyList<CategoryCardDto>> Handle(ListCategoryCardsQuery query, CancellationToken ct);
}
