using Blog.Application.Features.Favorites.Contracts.AddFavorite;
using FluentValidation;

namespace Blog.Application.Features.Favorites.Validation;

public sealed class AddFavoriteRequestValidator : AbstractValidator<AddFavoriteRequest>
{
    public AddFavoriteRequestValidator()
    {
        RuleFor(x => x.PostId).NotEmpty();
    }
}
