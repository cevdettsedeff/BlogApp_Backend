using Blog.Application.Abstractions.Persistence;
using Blog.Application.Abstractions.Auth;
using Blog.Application.Common.Localization;
using Blog.Application.Features.Posts.Contracts.CreatePost;
using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.CreatePost;

public sealed class CreatePostHandler : ICreatePostHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public CreatePostHandler(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<CreatePostResponse> Handle(CreatePostRequest request, CancellationToken ct)
    {
        var currentUserId = _currentUser.UserId ?? throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.LoginRequired, "Login required.");
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == currentUserId, ct)
                   ?? throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.UserNotFound, "User not found.");

        Guid authorId;
        if (user.Role == UserRole.Author)
        {
            var author = await _db.AuthorProfiles.FirstOrDefaultAsync(x => x.UserId == user.Id, ct);
            if (author is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.AuthorProfileNotFound, "Author profile not found.");
            authorId = author.Id;
        }
        else if (user.Role == UserRole.Admin)
        {
            if (!await _db.AuthorProfiles.AnyAsync(x => x.Id == request.AuthorId, ct))
                throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.AuthorNotFound, "Author not found.");
            authorId = request.AuthorId;
        }
        else
        {
            throw new Blog.Application.Common.Exceptions.ApiException(403, Blog.Application.Common.Exceptions.ErrorCodes.PostCreateForbidden, "Only admin or author can create posts.");
        }

        // FK guards
        if (!await _db.Categories.AnyAsync(x => x.Id == request.CategoryId, ct))
            throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.CategoryNotFound, "Category not found.");

        var language = SupportedLanguages.ParseOrDefault(request.Language);
        var slug = await GenerateUniqueSlug(request.Title, language, ct);

        var post = new Post
        {
            Title = request.Title.Trim(),
            Summary = request.Summary.Trim(),
            Content = request.Content,
            Slug = slug,
            Language = language,
            CategoryId = request.CategoryId,
            AuthorId = authorId,
            CoverImageUrl = request.CoverImageUrl,
            Status = Blog.Domain.Enums.PostStatus.Draft
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync(ct);

        return new CreatePostResponse(post.Id, post.Slug);
    }

    private async Task<string> GenerateUniqueSlug(string title, Blog.Domain.Enums.LanguageCode language, CancellationToken ct)
    {
        var baseSlug = Slugify(title);
        var slug = baseSlug;
        var i = 2;

        while (await _db.Posts.AnyAsync(x => x.Slug == slug && x.Language == language, ct))
        {
            slug = $"{baseSlug}-{i}";
            i++;
        }
        return slug;
    }

    private static string Slugify(string text)
    {
        text = text.Trim().ToLowerInvariant();
        var chars = text.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
        var slug = new string(chars);
        while (slug.Contains("--")) slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }
}
