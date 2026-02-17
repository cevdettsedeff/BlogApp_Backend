namespace Blog.Application.Abstractions.Notifications
{
    public interface IRealtimeNotifier
    {
        Task NotifyPostViewAsync(Features.Posts.Contracts.IncrementPostView.PostViewNotification notification, CancellationToken ct);
        Task NotifySupportRequestCreatedAsync(Features.SupportRequests.Contracts.Realtime.SupportRequestCreatedNotification notification, CancellationToken ct);
    }
}
