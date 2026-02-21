using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Exceptions;
using Blog.Application.Features.Favorites.Contracts.AddFavorite;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Favorites.Handlers.AddFavorite;

public sealed class AddFavoriteHandler : IAddFavoriteHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public AddFavoriteHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<AddFavoriteResponse> Handle(AddFavoriteRequest request, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var userId = _currentUser.UserId.Value;

        // Post var mý? (soft delete ise global filter yüzünden yok sayýlýr)
        var postExists = await _db.Posts.AnyAsync(x => x.Id == request.PostId, ct);
        if (!postExists)
            throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.PostNotFound, "Post not found.");

        // Zaten favoride mi?
        var already = await _db.UserFavoritePosts
            .AnyAsync(x => x.UserId == userId && x.PostId == request.PostId, ct);

        if (already)
            return new AddFavoriteResponse(true);

        _db.UserFavoritePosts.Add(new UserFavoritePost
        {
            UserId = userId,
            PostId = request.PostId
        });

        await _db.SaveChangesAsync(ct);
        return new AddFavoriteResponse(true);
    }
}
