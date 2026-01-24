using Blog.Application.Features.Profile.Contracts.GetProfile;
using Blog.Application.Features.Profile.Contracts.UpdateEmail;
using Blog.Application.Features.Profile.Contracts.UpdatePassword;
using Blog.Application.Features.Profile.Contracts.UpdateSocials;
using Blog.Application.Features.Profile.Handlers.GetProfile;
using Blog.Application.Features.Profile.Handlers.UpdateEmail;
using Blog.Application.Features.Profile.Handlers.UpdatePassword;
using Blog.Application.Features.Profile.Handlers.UpdateSocials;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public sealed class ProfileController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> Get(
        [FromServices] IGetProfileHandler handler,
        CancellationToken ct)
        => Ok(await handler.Handle(new GetProfileQuery(), ct));

    [HttpPut("email")]
    public async Task<ActionResult<UpdateEmailResponse>> UpdateEmail(
        [FromServices] IUpdateEmailHandler handler,
        [FromBody] UpdateEmailRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpPut("password")]
    public async Task<ActionResult<UpdatePasswordResponse>> UpdatePassword(
        [FromServices] IUpdatePasswordHandler handler,
        [FromBody] UpdatePasswordRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpPut("socials")]
    public async Task<ActionResult<UpdateSocialsResponse>> UpdateSocials(
        [FromServices] IUpdateSocialsHandler handler,
        [FromBody] UpdateSocialsRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));
}
