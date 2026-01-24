using Blog.Application.Features.Auth.Contracts.GoogleLogin;
using Blog.Application.Features.Auth.Contracts.Login;
using Blog.Application.Features.Auth.Contracts.Logout;
using Blog.Application.Features.Auth.Contracts.Me;
using Blog.Application.Features.Auth.Contracts.RefreshToken;
using Blog.Application.Features.Auth.Contracts.Register;
using Blog.Application.Features.Auth.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponse>> Register(
        [FromServices] IRegisterHandler handler,
        [FromBody] RegisterRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromServices] ILoginHandler handler,
        [FromBody] LoginRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpPost("google")]
    public async Task<ActionResult<AuthResponse>> Google(
        [FromServices] IGoogleLoginHandler handler,
        [FromBody] GoogleLoginRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(
        [FromServices] IRefreshTokenHandler handler,
        [FromBody] RefreshTokenRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [HttpPost("logout")]
    public async Task<ActionResult<LogoutResponse>> Logout(
        [FromServices] ILogoutHandler handler,
        [FromBody] LogoutRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<MeDto>> Me(
        [FromServices] IGetMeHandler handler,
        CancellationToken ct)
        => Ok(await handler.Handle(new GetMeQuery(), ct));
}
