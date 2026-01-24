using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Posts.Contracts.CreatePost;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.CreatePost;

public sealed class CreatePostHandler : ICreatePostHandler
{
    private readonly IAppDbContext _db;
    public CreatePostHandler(IAppDbContext db) => _db = db;

    public async Task<CreatePostResponse> Handle(CreatePostRequest request, CancellationToken ct)
    {
        // FK guards
        if (!await _db.Categories.AnyAsync(x => x.Id == request.CategoryId, ct))
            throw new InvalidOperationException("Category not found.");

        if (!await _db.AuthorProfiles.AnyAsync(x => x.Id == request.AuthorId, ct))
            throw new InvalidOperationException("Author not found.");

        var slug = await GenerateUniqueSlug(request.Title, ct);

        var post = new Post
        {
            Title = request.Title.Trim(),
            Summary = request.Summary.Trim(),
            Content = request.Content,
            Slug = slug,
            CategoryId = request.CategoryId,
            AuthorId = request.AuthorId,
            CoverImageUrl = request.CoverImageUrl,
            Status = Blog.Domain.Enums.PostStatus.Draft
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync(ct);

        return new CreatePostResponse(post.Id, post.Slug);
    }

    private async Task<string> GenerateUniqueSlug(string title, CancellationToken ct)
    {
        var baseSlug = Slugify(title);
        var slug = baseSlug;
        var i = 2;

        while (await _db.Posts.AnyAsync(x => x.Slug == slug, ct))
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
