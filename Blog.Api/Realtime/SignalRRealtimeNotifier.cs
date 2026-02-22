using Blog.Api.Hubs;
using Blog.Application.Abstractions.Notifications;
using Blog.Application.Features.Auth.Contracts.Realtime;
using Blog.Application.Features.Comments.Contracts.Realtime;
using Blog.Application.Features.Posts.Contracts.IncrementPostView;
using Blog.Application.Features.SupportRequests.Contracts.Realtime;
using Microsoft.AspNetCore.SignalR;

namespace Blog.Api.Realtime;

public sealed class SignalRRealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<PostViewsHub> _hub;

    public SignalRRealtimeNotifier(IHubContext<PostViewsHub> hub)
    {
        _hub = hub;
    }

    public Task NotifyPostViewAsync(PostViewNotification notification, CancellationToken ct)
        => _hub.Clients.All.SendAsync("PostViewIncremented", notification, ct);

    public Task NotifySupportRequestCreatedAsync(SupportRequestCreatedNotification notification, CancellationToken ct)
        => _hub.Clients.All.SendAsync("SupportRequestCreated", notification, ct);

    public Task NotifyCommentCreatedAsync(CommentCreatedNotification notification, CancellationToken ct)
        => _hub.Clients.All.SendAsync("CommentCreated", notification, ct);

    public Task NotifyUserRegisteredAsync(UserRegisteredNotification notification, CancellationToken ct)
        => _hub.Clients.All.SendAsync("UserRegistered", notification, ct);

    public Task NotifyUserLoggedInAsync(UserLoggedInNotification notification, CancellationToken ct)
        => _hub.Clients.All.SendAsync("UserLoggedIn", notification, ct);
}
