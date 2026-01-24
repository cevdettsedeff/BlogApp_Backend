using Blog.Application.Features.Profile.Contracts.UpdateEmail;

namespace Blog.Application.Features.Profile.Handlers.UpdateEmail;

public interface IUpdateEmailHandler
{
    Task<UpdateEmailResponse> Handle(UpdateEmailRequest request, CancellationToken ct);
}
