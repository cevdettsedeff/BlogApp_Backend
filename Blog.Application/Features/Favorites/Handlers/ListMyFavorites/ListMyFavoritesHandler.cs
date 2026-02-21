using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Contracts.Paging;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Favorites.Contracts.ListMyFavorites;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Favorites.Handlers.ListMyFavorites;

public sealed class ListMyFavoritesHandler : IListMyFavoritesHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public ListMyFavoritesHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<PagedResponse<FavoritePostDto>> Handle(ListMyFavoritesQuery query, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var userId = _currentUser.UserId.Value;

        var page = query.Paging.Page;
        var size = query.Paging.PageSize;

        var baseQ = _db.UserFavoritePosts
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        var total = await baseQ.CountAsync(ct);

        // Favoriye eklenme zamanýna göre sýralýyoruz (UserFavoritePost.CreatedAt)
        var items = await baseQ
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Join(_db.Posts.AsNoTracking(),
                fav => fav.PostId,
                post => post.Id,
                (fav, post) => new FavoritePostDto(
                    post.Id,
                    post.Title,
                    post.Slug,
                    post.CoverImageUrl,
                    fav.CreatedAt
                ))
            .ToListAsync(ct);

        return new PagedResponse<FavoritePostDto>(items, page, size, total);
    }
}
