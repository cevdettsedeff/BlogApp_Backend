using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Favorites.Contracts.RemoveFavorite;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Favorites.Handlers.RemoveFavorite;

public sealed class RemoveFavoriteHandler : IRemoveFavoriteHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public RemoveFavoriteHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<RemoveFavoriteResponse> Handle(RemoveFavoriteRequest request, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var userId = _currentUser.UserId.Value;

        var fav = await _db.UserFavoritePosts
            .FirstOrDefaultAsync(x => x.UserId == userId && x.PostId == request.PostId, ct);

        if (fav is null)
            return new RemoveFavoriteResponse(true); // idempotent

        _db.UserFavoritePosts.Remove(fav); // favorites için hard delete OK
        await _db.SaveChangesAsync(ct);

        return new RemoveFavoriteResponse(true);
    }
}
