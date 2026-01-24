using Blog.Application.Features.Settings.Contracts.GetPublicSettings;
using Blog.Application.Features.Settings.Handlers.GetPublicSettings;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/settings")]
public sealed class PublicSettingsController : ControllerBase
{
    [HttpGet("public")]
    public async Task<ActionResult<PublicSettingsDto>> GetPublic(
        [FromServices] IGetPublicSettingsHandler handler,
        CancellationToken ct)
        => Ok(await handler.Handle(new GetPublicSettingsQuery(), ct));
}
