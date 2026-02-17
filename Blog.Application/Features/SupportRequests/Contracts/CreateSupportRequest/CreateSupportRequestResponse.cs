namespace Blog.Application.Features.SupportRequests.Contracts.CreateSupportRequest;

public sealed record CreateSupportRequestResponse(
    Guid Id,
    bool Success
);

