namespace Blog.Application.Features.Auth.Contracts.Realtime;

public sealed record UserLoggedInNotification(
    Guid UserId,
    string DisplayName,
    string Email,
    string Role,
    DateTimeOffset LoggedInAt
);
