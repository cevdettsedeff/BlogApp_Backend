namespace Blog.Application.Features.SupportRequests.Contracts.AdminListSupportRequests;

public sealed record AdminSupportRequestDto(
    Guid Id,
    Guid UserId,
    string UserDisplayName,
    string UserEmail,
    string Subject,
    string Content,
    string Status,
    DateTimeOffset CreatedAt
);

