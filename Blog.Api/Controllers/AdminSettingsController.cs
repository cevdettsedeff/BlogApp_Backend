using Blog.Application.Features.Settings.Contracts.GetAdminSettings;
using Blog.Application.Features.Settings.Contracts.SetFeaturedPost;
using Blog.Application.Features.Settings.Contracts.UpdateSettings;
using Blog.Application.Features.Settings.Handlers.GetAdminSettings;
using Blog.Application.Features.Settings.Handlers.SetFeaturedPost;
using Blog.Application.Features.Settings.Handlers.UpdateSettings;
using Blog.Application.Common.Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

/// <summary>
/// Admin site ayarları yönetimi.
/// </summary>
[ApiController]
[Route("api/admin/settings")]
[Authorize(Roles = "Admin")]
public sealed class AdminSettingsController : ControllerBase
{
    /// <summary>
    /// Admin ayarlarını getirir (language zorunlu).
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<AdminSettingsDto>> Get(
        [FromServices] IGetAdminSettingsHandler handler,
        [FromQuery] string? language,
        CancellationToken ct)
    {
        if (!SupportedLanguages.TryParse(language, out var lang))
            return BadRequest("language is required and must be 'tr' or 'en'.");

        return Ok(await handler.Handle(new GetAdminSettingsQuery(lang), ct));
    }

    /// <summary>
    /// Admin ayarlarını günceller.
    /// </summary>
    [HttpPut]
    public async Task<ActionResult<UpdateSettingsResponse>> Update(
        [FromServices] IUpdateSettingsHandler handler,
        [FromBody] UpdateSettingsRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// Öne çıkan postu günceller.
    /// </summary>
    [HttpPut("featured-post")]
    public async Task<ActionResult<SetFeaturedPostResponse>> SetFeaturedPost(
        [FromServices] ISetFeaturedPostHandler handler,
        [FromBody] SetFeaturedPostRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));
}
