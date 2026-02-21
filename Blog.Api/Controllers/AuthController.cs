using Blog.Application.Features.Auth.Contracts.GoogleLogin;
using Blog.Application.Features.Auth.Contracts.Login;
using Blog.Application.Features.Auth.Contracts.Logout;
using Blog.Application.Features.Auth.Contracts.Me;
using Blog.Application.Features.Auth.Contracts.RefreshToken;
using Blog.Application.Features.Auth.Contracts.Register;
using Blog.Application.Features.Auth.Contracts.EmailVerification;
using Blog.Application.Features.Auth.Contracts.PasswordReset;
using Blog.Application.Features.Auth.Handlers;
using Blog.Application.Features.Auth.Handlers.EmailVerification;
using Blog.Application.Features.Auth.Handlers.PasswordReset;
using Blog.Application.Features.Auth.Contracts.TwoFactor;
using Blog.Application.Features.Auth.Handlers.TwoFactor;
using Blog.Api.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Blog.Application.Options;
using System.Security.Cryptography;

namespace Blog.Api.Controllers;

/// <summary>
/// Kimlik doğrulama ve güvenlik işlemleri.
/// </summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private const string CsrfCookieName = "csrf_token";
    private const string CsrfHeaderName = "X-CSRF-Token";

    /// <summary>
    /// Yeni kullanıcı kaydı oluşturur.
    /// </summary>
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<RegisterResponse>> Register(
        [FromServices] IRegisterHandler handler,
        [FromBody] RegisterRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// Email/şifre ile giriş yapar (refresh token cookie olarak set edilir).
    /// </summary>
    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromServices] ILoginHandler handler,
        [FromServices] IOptions<SecurityOptions> securityOptions,
        [FromBody] LoginRequest request,
        CancellationToken ct)
    {
        var res = await handler.Handle(request, ct);
        SetRefreshCookie(res.RefreshToken, securityOptions);
        return Ok(new AuthResponse(res.AccessToken, res.ExpiresAt, res.User));
    }

    /// <summary>
    /// Google ile giriş yapar (refresh token cookie olarak set edilir).
    /// </summary>
    [HttpPost("google")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthResponse>> Google(
        [FromServices] IGoogleLoginHandler handler,
        [FromServices] IOptions<SecurityOptions> securityOptions,
        [FromBody] GoogleLoginRequest request,
        CancellationToken ct)
    {
        var res = await handler.Handle(request, ct);
        SetRefreshCookie(res.RefreshToken, securityOptions);
        return Ok(new AuthResponse(res.AccessToken, res.ExpiresAt, res.User));
    }

    /// <summary>
    /// Refresh token ile access token yeniler (cookie).
    /// </summary>
    [HttpPost("refresh")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthResponse>> Refresh(
        [FromServices] IRefreshTokenHandler handler,
        [FromServices] IOptions<SecurityOptions> securityOptions,
        [FromServices] IConfiguration configuration,
        [FromBody] RefreshTokenRequest request,
        CancellationToken ct)
    {
        if (!IsTrustedBrowserOrigin(Request, configuration) || !HasValidCsrfToken(Request))
            return ForbiddenRequest("Invalid antiforgery validation.");

        var token = request.RefreshToken ?? Request.Cookies[securityOptions.Value.RefreshCookie.Name];
        var res = await handler.Handle(new RefreshTokenRequest(token), ct);
        SetRefreshCookie(res.RefreshToken, securityOptions);
        return Ok(new AuthResponse(res.AccessToken, res.ExpiresAt, res.User));
    }

    /// <summary>
    /// Oturumu kapatır ve refresh token'ı revoke eder (cookie temizlenir).
    /// </summary>
    [HttpPost("logout")]
    public async Task<ActionResult<LogoutResponse>> Logout(
        [FromServices] ILogoutHandler handler,
        [FromServices] IOptions<SecurityOptions> securityOptions,
        [FromServices] IConfiguration configuration,
        [FromBody] LogoutRequest request,
        CancellationToken ct)
    {
        if (!IsTrustedBrowserOrigin(Request, configuration) || !HasValidCsrfToken(Request))
            return ForbiddenRequest("Invalid antiforgery validation.");

        var token = request.RefreshToken ?? Request.Cookies[securityOptions.Value.RefreshCookie.Name];
        var res = await handler.Handle(new LogoutRequest(token), ct);
        ClearRefreshCookie(securityOptions);
        return Ok(res);
    }

    /// <summary>
    /// Giriş yapan kullanıcının bilgilerini döner.
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<MeDto>> Me(
        [FromServices] IGetMeHandler handler,
        CancellationToken ct)
        => Ok(await handler.Handle(new GetMeQuery(), ct));

    /// <summary>
    /// Email doğrulama isteği oluşturur.
    /// </summary>
    [HttpPost("email/verification-request")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<RequestEmailVerificationResponse>> RequestEmailVerification(
        [FromServices] IRequestEmailVerificationHandler handler,
        [FromBody] RequestEmailVerificationRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// Email doğrulama token'ını doğrular.
    /// </summary>
    [HttpPost("email/verify")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<VerifyEmailResponse>> VerifyEmail(
        [FromServices] IVerifyEmailHandler handler,
        [FromBody] VerifyEmailRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// Şifre sıfırlama isteği oluşturur.
    /// </summary>
    [HttpPost("password/reset-request")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<RequestPasswordResetResponse>> RequestPasswordReset(
        [FromServices] IRequestPasswordResetHandler handler,
        [FromBody] RequestPasswordResetRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// Şifre sıfırlama işlemini tamamlar.
    /// </summary>
    [HttpPost("password/reset")]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<ResetPasswordResponse>> ResetPassword(
        [FromServices] IResetPasswordHandler handler,
        [FromBody] ResetPasswordRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// 2FA kurulumunu başlatır (OTP URI döner).
    /// </summary>
    [Authorize]
    [HttpPost("2fa/setup")]
    public async Task<ActionResult<TwoFactorSetupResponse>> TwoFactorSetup(
        [FromServices] ITwoFactorSetupHandler handler,
        CancellationToken ct)
        => Ok(await handler.Handle(ct));

    /// <summary>
    /// 2FA doğrulaması ile 2FA'yı etkinleştirir.
    /// </summary>
    [Authorize]
    [HttpPost("2fa/verify")]
    public async Task<ActionResult<bool>> TwoFactorVerify(
        [FromServices] ITwoFactorVerifyHandler handler,
        [FromBody] TwoFactorVerifyRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    /// <summary>
    /// 2FA'yı devre dışı bırakır.
    /// </summary>
    [Authorize]
    [HttpPost("2fa/disable")]
    public async Task<ActionResult<bool>> TwoFactorDisable(
        [FromServices] ITwoFactorDisableHandler handler,
        [FromBody] TwoFactorDisableRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));

    private void SetRefreshCookie(string? refreshToken, IOptions<SecurityOptions> securityOptions)
    {
        if (string.IsNullOrWhiteSpace(refreshToken)) return;

        var opt = securityOptions.Value.RefreshCookie;
        var sameSite = opt.SameSite switch
        {
            "Strict" => SameSiteMode.Strict,
            "None" => SameSiteMode.None,
            _ => SameSiteMode.Lax
        };

        Response.Cookies.Append(opt.Name, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = opt.Secure,
            SameSite = sameSite,
            Path = opt.Path
        });

        SetCsrfCookie(opt.Secure, sameSite);
    }

    private void ClearRefreshCookie(IOptions<SecurityOptions> securityOptions)
    {
        var opt = securityOptions.Value.RefreshCookie;
        Response.Cookies.Delete(opt.Name, new CookieOptions
        {
            Path = opt.Path
        });

        Response.Cookies.Delete(CsrfCookieName, new CookieOptions
        {
            Path = "/"
        });
    }

    private static bool IsTrustedBrowserOrigin(HttpRequest request, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>();

        var origin = request.Headers.Origin.ToString();
        if (!string.IsNullOrWhiteSpace(origin))
        {
            return allowedOrigins.Any(allowed => string.Equals(
                allowed.TrimEnd('/'),
                origin.TrimEnd('/'),
                StringComparison.OrdinalIgnoreCase));
        }

        var secFetchSite = request.Headers["Sec-Fetch-Site"].ToString();
        if (string.Equals(secFetchSite, "cross-site", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }

    private static bool HasValidCsrfToken(HttpRequest request)
    {
        var cookieToken = request.Cookies[CsrfCookieName];
        if (string.IsNullOrWhiteSpace(cookieToken))
            return false;

        var headerToken = request.Headers[CsrfHeaderName].ToString();
        if (string.IsNullOrWhiteSpace(headerToken))
            return false;

        return string.Equals(cookieToken, headerToken, StringComparison.Ordinal);
    }

    private void SetCsrfCookie(bool secure, SameSiteMode sameSite)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");

        Response.Cookies.Append(CsrfCookieName, token, new CookieOptions
        {
            HttpOnly = false,
            Secure = secure,
            SameSite = sameSite,
            Path = "/"
        });
    }

    private ActionResult ForbiddenRequest(string message)
    {
        return StatusCode(StatusCodes.Status403Forbidden, new ApiErrorResponse(
            Message: message,
            Code: Blog.Application.Common.Exceptions.ErrorCodes.Forbidden,
            CorrelationId: HttpContext.TraceIdentifier));
    }
}
