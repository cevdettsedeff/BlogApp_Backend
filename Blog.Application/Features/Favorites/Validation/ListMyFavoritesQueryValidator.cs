using Blog.Application.Features.Favorites.Contracts.ListMyFavorites;
using FluentValidation;

namespace Blog.Application.Features.Favorites.Validation;

public sealed class ListMyFavoritesQueryValidator : AbstractValidator<ListMyFavoritesQuery>
{
    public ListMyFavoritesQueryValidator()
    {
        RuleFor(x => x.Paging.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Paging.PageSize).InclusiveBetween(1, 100);
    }
}
