using Blog.Application.Features.Settings.Contracts.GetAdminSettings;

namespace Blog.Application.Features.Settings.Handlers.GetAdminSettings;

public interface IGetAdminSettingsHandler
{
    Task<AdminSettingsDto> Handle(GetAdminSettingsQuery query, CancellationToken ct);
}
