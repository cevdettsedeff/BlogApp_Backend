namespace Blog.Application.Features.SupportRequests.Contracts.Realtime;

public sealed record SupportRequestCreatedNotification(
    Guid RequestId,
    Guid UserId,
    string UserDisplayName,
    string UserEmail,
    string Subject,
    DateTimeOffset CreatedAt
);

