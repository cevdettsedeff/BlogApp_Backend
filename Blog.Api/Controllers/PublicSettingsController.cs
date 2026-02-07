using Blog.Application.Features.Settings.Contracts.GetPublicSettings;
using Blog.Application.Features.Settings.Handlers.GetPublicSettings;
using Blog.Application.Common.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

/// <summary>
/// Public site ayarları endpoint'leri.
/// </summary>
[ApiController]
[Route("api/{lang:regex(^tr|en$)}/settings")]
public sealed class PublicSettingsController : ControllerBase
{
    /// <summary>
    /// Public ayarları getirir.
    /// </summary>
    [HttpGet("public")]
    public async Task<ActionResult<PublicSettingsDto>> GetPublic(
        [FromServices] IGetPublicSettingsHandler handler,
        [FromRoute] string lang,
        CancellationToken ct)
    {
        var language = SupportedLanguages.ParseOrDefault(lang);
        return Ok(await handler.Handle(new GetPublicSettingsQuery(language), ct));
    }
}
