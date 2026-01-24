using Blog.Application.Features.Favorites.Contracts.RemoveFavorite;
using FluentValidation;

namespace Blog.Application.Features.Favorites.Validation;

public sealed class RemoveFavoriteRequestValidator : AbstractValidator<RemoveFavoriteRequest>
{
    public RemoveFavoriteRequestValidator()
    {
        RuleFor(x => x.PostId).NotEmpty();
    }
}
