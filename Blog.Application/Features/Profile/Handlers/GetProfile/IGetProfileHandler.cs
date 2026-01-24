using Blog.Application.Features.Profile.Contracts.GetProfile;

namespace Blog.Application.Features.Profile.Handlers.GetProfile;

public interface IGetProfileHandler
{
    Task<ProfileDto> Handle(GetProfileQuery query, CancellationToken ct);
}
