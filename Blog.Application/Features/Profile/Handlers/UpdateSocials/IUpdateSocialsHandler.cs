using Blog.Application.Features.Profile.Contracts.UpdateSocials;

namespace Blog.Application.Features.Profile.Handlers.UpdateSocials;

public interface IUpdateSocialsHandler
{
    Task<UpdateSocialsResponse> Handle(UpdateSocialsRequest request, CancellationToken ct);
}
