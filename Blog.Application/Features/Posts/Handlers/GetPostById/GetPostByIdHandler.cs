using Blog.Application.Abstractions.Persistence;
using Blog.Application.Abstractions.Auth;
using Blog.Application.Common.Localization;
using Blog.Application.Features.Posts.Contracts.GetPostById;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.GetPostById;

public sealed class GetPostByIdHandler : IGetPostByIdHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public GetPostByIdHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<AdminPostDetailDto> Handle(GetPostByIdQuery query, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == _currentUser.UserId.Value, ct);

        if (user is null)
            throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.UserNotFound, "User not found.");

        var q = _db.Posts.AsNoTracking()
            .Where(p => p.Id == query.Id);

        if (user.Role == UserRole.Author)
        {
            q = q.Where(p => p.Author.UserId == user.Id);
        }

        var post = await q
            .Select(p => new AdminPostDetailDto(
                p.Id,
                p.Title,
                p.Slug,
                p.Summary,
                p.Content,
                p.CoverImageUrl,
                SupportedLanguages.ToCode(p.Language),
                p.Status.ToString(),
                p.CategoryId,
                p.Category.Translations
                    .Where(t => t.Language == SupportedLanguages.Default)
                    .Select(t => t.Name)
                    .FirstOrDefault() ?? string.Empty,
                p.AuthorId,
                p.Author.DisplayName,
                p.CreatedAt,
                p.PublishedAt
            ))
            .FirstOrDefaultAsync(ct);

        return post ?? throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.PostNotFound, "Post not found.");
    }
}
