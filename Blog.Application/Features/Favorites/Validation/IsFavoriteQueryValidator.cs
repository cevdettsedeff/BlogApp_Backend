using Blog.Application.Features.Favorites.Contracts.IsFavorite;
using FluentValidation;

namespace Blog.Application.Features.Favorites.Validation;

public sealed class IsFavoriteQueryValidator : AbstractValidator<IsFavoriteQuery>
{
    public IsFavoriteQueryValidator()
    {
        RuleFor(x => x.PostId).NotEmpty();
    }
}
