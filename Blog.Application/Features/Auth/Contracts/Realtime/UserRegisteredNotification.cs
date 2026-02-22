namespace Blog.Application.Features.Auth.Contracts.Realtime;

public sealed record UserRegisteredNotification(
    Guid UserId,
    string DisplayName,
    string Email,
    string Role,
    DateTimeOffset CreatedAt
);
