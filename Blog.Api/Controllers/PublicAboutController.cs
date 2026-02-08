using Blog.Application.Common.Localization;
using Blog.Application.Features.About.Contracts.GetPublicAbout;
using Blog.Application.Features.About.Handlers.GetPublicAbout;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

/// <summary>
/// Public about endpoints.
/// </summary>
[ApiController]
[Route("api/{lang:regex(^tr|en$)}/about")]
public sealed class PublicAboutController : ControllerBase
{
    /// <summary>
    /// Returns public about/team details.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PublicAboutDto>> Get(
        [FromServices] IGetPublicAboutHandler handler,
        [FromRoute] string lang,
        CancellationToken ct)
    {
        var language = SupportedLanguages.ParseOrDefault(lang);
        var res = await handler.Handle(new GetPublicAboutQuery(language), ct);
        return Ok(res);
    }
}
