namespace Blog.Application.Features.Favorites.Contracts.ListMyFavorites
{
    public sealed record FavoritePostDto(
        Guid PostId,
        string Title,
        string Slug,
        string? CoverImageUrl,
        DateTimeOffset FavoritedAt
    );
}
