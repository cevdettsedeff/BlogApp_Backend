using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Posts.Contracts.DeletePost;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.DeletePost;

public sealed class DeletePostHandler : IDeletePostHandler
{
    private readonly IAppDbContext _db;
    public DeletePostHandler(IAppDbContext db) => _db = db;

    public async Task<DeletePostResponse> Handle(DeletePostRequest request, CancellationToken ct)
    {
        var post = await _db.Posts.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (post is null) throw new InvalidOperationException("Post not found.");

        _db.Posts.Remove(post); // soft delete
        await _db.SaveChangesAsync(ct);

        return new DeletePostResponse(true);
    }
}
