using Blog.Application.Features.Profile.Contracts.UpdatePassword;

namespace Blog.Application.Features.Profile.Handlers.UpdatePassword;

public interface IUpdatePasswordHandler
{
    Task<UpdatePasswordResponse> Handle(UpdatePasswordRequest request, CancellationToken ct);
}
