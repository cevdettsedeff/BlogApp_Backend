using Blog.Application.Abstractions.Persistence;
using Blog.Application.Abstractions.Auth;
using Blog.Application.Common.Localization;
using Blog.Application.Features.Posts.Contracts.UpdatePost;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.UpdatePost;

public sealed class UpdatePostHandler : IUpdatePostHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public UpdatePostHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<UpdatePostResponse> Handle(Guid id, UpdatePostRequest request, CancellationToken ct)
    {
        var currentUserId = _currentUser.UserId ?? throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.LoginRequired, "Login required.");
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == currentUserId, ct)
                   ?? throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.UserNotFound, "User not found.");

        var post = await _db.Posts
            .Include(x => x.Author)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (post is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.PostNotFound, "Post not found.");

        if (user.Role == UserRole.Author && post.Author.UserId != user.Id)
            throw new Blog.Application.Common.Exceptions.ApiException(403, Blog.Application.Common.Exceptions.ErrorCodes.PostEditForbidden, "You can only edit your own posts.");

        if (!await _db.Categories.AnyAsync(x => x.Id == request.CategoryId, ct))
            throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.CategoryNotFound, "Category not found.");

        if (SupportedLanguages.TryParse(request.Language, out var normalizedLanguage) && post.Language != normalizedLanguage)
        {
            var slugConflict = await _db.Posts.AnyAsync(
                x => x.Id != post.Id && x.Slug == post.Slug && x.Language == normalizedLanguage,
                ct);
            if (slugConflict)
                throw new Blog.Application.Common.Exceptions.ApiException(409, Blog.Application.Common.Exceptions.ErrorCodes.PostSlugExists, "Slug already exists for the selected language.");

            post.Language = normalizedLanguage;
        }

        post.Title = request.Title.Trim();
        post.Summary = request.Summary.Trim();
        post.Content = request.Content;
        post.CategoryId = request.CategoryId;
        post.CoverImageUrl = request.CoverImageUrl;

        await _db.SaveChangesAsync(ct);
        return new UpdatePostResponse(post.Id, post.Slug);
    }
}
