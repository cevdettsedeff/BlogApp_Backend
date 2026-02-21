using Blog.Application.Abstractions.Notifications;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Exceptions;
using Blog.Application.Features.Posts.Contracts.IncrementPostView;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.IncrementPostView;

public sealed class IncrementPostViewHandler : IIncrementPostViewHandler
{
    private readonly IAppDbContext _db;
    private readonly IRealtimeNotifier _notifier;

    public IncrementPostViewHandler(IAppDbContext db, IRealtimeNotifier notifier)
    {
        _db = db;
        _notifier = notifier;
    }

    public async Task<IncrementPostViewResponse> Handle(IncrementPostViewRequest request, CancellationToken ct)
    {
        var post = await _db.Posts.FirstOrDefaultAsync(p => p.Id == request.PostId, ct);
        if (post is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.PostNotFound, "Post not found.");
        if (post.Status != PostStatus.Published)
            throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.PostNotPublished, "Post not published.");

        post.ViewCount += 1;
        await _db.SaveChangesAsync(ct);

        await _notifier.NotifyPostViewAsync(
            new PostViewNotification(post.Id, post.Title, post.ViewCount, DateTimeOffset.UtcNow),
            ct);

        return new IncrementPostViewResponse(post.ViewCount);
    }
}
