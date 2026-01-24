using Blog.Application.Features.Settings.Contracts.GetPublicSettings;

namespace Blog.Application.Features.Settings.Handlers.GetPublicSettings;

public interface IGetPublicSettingsHandler
{
    Task<PublicSettingsDto> Handle(GetPublicSettingsQuery query, CancellationToken ct);
}
