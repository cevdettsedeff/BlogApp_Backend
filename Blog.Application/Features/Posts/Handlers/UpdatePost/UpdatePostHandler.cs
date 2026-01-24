using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Posts.Contracts.UpdatePost;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.UpdatePost;

public sealed class UpdatePostHandler : IUpdatePostHandler
{
    private readonly IAppDbContext _db;
    public UpdatePostHandler(IAppDbContext db) => _db = db;

    public async Task<UpdatePostResponse> Handle(Guid id, UpdatePostRequest request, CancellationToken ct)
    {
        var post = await _db.Posts.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (post is null) throw new InvalidOperationException("Post not found.");

        if (!await _db.Categories.AnyAsync(x => x.Id == request.CategoryId, ct))
            throw new InvalidOperationException("Category not found.");

        post.Title = request.Title.Trim();
        post.Summary = request.Summary.Trim();
        post.Content = request.Content;
        post.CategoryId = request.CategoryId;
        post.CoverImageUrl = request.CoverImageUrl;

        await _db.SaveChangesAsync(ct);
        return new UpdatePostResponse(post.Id, post.Slug);
    }
}
