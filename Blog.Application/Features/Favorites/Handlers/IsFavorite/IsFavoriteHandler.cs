using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Favorites.Contracts.IsFavorite;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Favorites.Handlers.IsFavorite;

public sealed class IsFavoriteHandler : IIsFavoriteHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public IsFavoriteHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IsFavoriteResponse> Handle(IsFavoriteQuery query, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var userId = _currentUser.UserId.Value;

        var isFav = await _db.UserFavoritePosts
            .AnyAsync(x => x.UserId == userId && x.PostId == query.PostId, ct);

        return new IsFavoriteResponse(isFav);
    }
}
