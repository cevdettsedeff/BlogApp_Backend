namespace Blog.Application.Abstractions.Notifications
{
    public interface IRealtimeNotifier
    {
        Task NotifyPostViewAsync(Features.Posts.Contracts.IncrementPostView.PostViewNotification notification, CancellationToken ct);
        Task NotifySupportRequestCreatedAsync(Features.SupportRequests.Contracts.Realtime.SupportRequestCreatedNotification notification, CancellationToken ct);
        Task NotifyCommentCreatedAsync(Features.Comments.Contracts.Realtime.CommentCreatedNotification notification, CancellationToken ct);
        Task NotifyUserRegisteredAsync(Features.Auth.Contracts.Realtime.UserRegisteredNotification notification, CancellationToken ct);
        Task NotifyUserLoggedInAsync(Features.Auth.Contracts.Realtime.UserLoggedInNotification notification, CancellationToken ct);
    }
}
