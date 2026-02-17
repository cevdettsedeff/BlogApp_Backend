using Blog.Application.Features.SupportRequests.Contracts.CreateSupportRequest;

namespace Blog.Application.Features.SupportRequests.Handlers.CreateSupportRequest;

public interface ICreateSupportRequestHandler
{
    Task<CreateSupportRequestResponse> Handle(CreateSupportRequestRequest request, CancellationToken ct);
}

