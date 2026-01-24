using Blog.Application.Features.Settings.Contracts.UpdateSettings;

namespace Blog.Application.Features.Settings.Handlers.UpdateSettings;

public interface IUpdateSettingsHandler
{
    Task<UpdateSettingsResponse> Handle(UpdateSettingsRequest request, CancellationToken ct);
}
