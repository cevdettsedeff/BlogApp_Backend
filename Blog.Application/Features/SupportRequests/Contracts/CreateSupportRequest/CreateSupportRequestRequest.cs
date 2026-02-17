namespace Blog.Application.Features.SupportRequests.Contracts.CreateSupportRequest;

public sealed record CreateSupportRequestRequest(
    string Subject,
    string Content
);

