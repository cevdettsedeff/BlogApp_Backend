using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Comments.Contracts.CreateComment;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Comments.Handlers.CreateComment;

public sealed class CreateCommentHandler : ICreateCommentHandler
{
    private readonly IAppDbContext _db;
    public CreateCommentHandler(IAppDbContext db) => _db = db;

    public async Task<CreateCommentResponse> Handle(CreateCommentRequest request, CancellationToken ct)
    {
        // post var mı?
        var postExists = await _db.Posts.AnyAsync(x => x.Id == request.PostId, ct);
        if (!postExists) throw new InvalidOperationException("Post not found.");

        // loginli ise user var mı?
        if (request.UserId.HasValue)
        {
            var userExists = await _db.Users.AnyAsync(x => x.Id == request.UserId.Value, ct);
            if (!userExists) throw new InvalidOperationException("User not found.");
        }

        var comment = new Comment
        {
            PostId = request.PostId,
            Content = request.Content.Trim(),
            UserId = request.UserId,
            GuestName = request.GuestName?.Trim(),
            GuestEmail = request.GuestEmail?.Trim().ToLowerInvariant(),
            Status = Blog.Domain.Enums.CommentStatus.Pending
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync(ct);

        return new CreateCommentResponse(comment.Id);
    }
}
