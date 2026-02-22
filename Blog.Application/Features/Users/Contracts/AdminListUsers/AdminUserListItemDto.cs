namespace Blog.Application.Features.Users.Contracts.AdminListUsers;

public sealed record AdminUserListItemDto(
    Guid Id,
    string DisplayName,
    string Email,
    string Role,
    string Status,
    DateTimeOffset CreatedAt,
    bool TwoFactorEnabled,
    DateTimeOffset? LastLoginAt
);
