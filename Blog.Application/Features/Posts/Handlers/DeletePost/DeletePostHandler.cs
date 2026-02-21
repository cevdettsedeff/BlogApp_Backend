using Blog.Application.Abstractions.Persistence;
using Blog.Application.Abstractions.Auth;
using Blog.Application.Features.Posts.Contracts.DeletePost;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.DeletePost;

public sealed class DeletePostHandler : IDeletePostHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public DeletePostHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<DeletePostResponse> Handle(DeletePostRequest request, CancellationToken ct)
    {
        var currentUserId = _currentUser.UserId ?? throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.LoginRequired, "Login required.");
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == currentUserId, ct)
                   ?? throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.UserNotFound, "User not found.");

        var post = await _db.Posts
            .Include(x => x.Author)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (post is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.PostNotFound, "Post not found.");

        if (user.Role == UserRole.Author && post.Author.UserId != user.Id)
            throw new Blog.Application.Common.Exceptions.ApiException(403, Blog.Application.Common.Exceptions.ErrorCodes.PostDeleteForbidden, "You can only delete your own posts.");

        _db.Posts.Remove(post); // soft delete
        await _db.SaveChangesAsync(ct);

        return new DeletePostResponse(true);
    }
}
