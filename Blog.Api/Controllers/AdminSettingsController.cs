using Blog.Application.Features.Settings.Contracts.GetAdminSettings;
using Blog.Application.Features.Settings.Contracts.SetFeaturedPost;
using Blog.Application.Features.Settings.Contracts.UpdateSettings;
using Blog.Application.Features.Settings.Handlers.GetAdminSettings;
using Blog.Application.Features.Settings.Handlers.SetFeaturedPost;
using Blog.Application.Features.Settings.Handlers.UpdateSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/admin/settings")]
[Authorize(Roles = "Admin")]
public sealed class AdminSettingsController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<AdminSettingsDto>> Get(
        [FromServices] IGetAdminSettingsHandler handler,
        CancellationToken ct)
        => Ok(await handler.Handle(new GetAdminSettingsQuery(), ct));

    [HttpPut]
    public async Task<ActionResult<UpdateSettingsResponse>> Update(
        [FromServices] IUpdateSettingsHandler handler,
        [FromBody] UpdateSettingsRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpPut("featured-post")]
    public async Task<ActionResult<SetFeaturedPostResponse>> SetFeaturedPost(
        [FromServices] ISetFeaturedPostHandler handler,
        [FromBody] SetFeaturedPostRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));
}
