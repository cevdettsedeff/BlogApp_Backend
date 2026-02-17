using Blog.Application.Features.Profile.Contracts.UpdateProfile;

namespace Blog.Application.Features.Profile.Handlers.UpdateProfile;

public interface IUpdateProfileHandler
{
    Task<UpdateProfileResponse> Handle(UpdateProfileRequest request, CancellationToken ct);
}
