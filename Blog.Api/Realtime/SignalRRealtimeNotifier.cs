using Blog.Api.Hubs;
using Blog.Application.Abstractions.Notifications;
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
}
