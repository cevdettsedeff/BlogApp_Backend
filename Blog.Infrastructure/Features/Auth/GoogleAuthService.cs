using Blog.Application.Abstractions.Auth;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;

namespace Blog.Infrastructure.Auth;

public sealed class GoogleAuthService : IGoogleAuthService
{
    private readonly IConfiguration _config;

    public GoogleAuthService(IConfiguration config)
    {
        _config = config;
    }

    public async Task<GoogleUserInfo> ValidateIdTokenAsync(string credential, CancellationToken ct)
    {
        var clientId = _config["GoogleAuth:ClientId"];
        if (string.IsNullOrWhiteSpace(clientId))
            throw new InvalidOperationException("GoogleAuth:ClientId missing");
        if (string.IsNullOrWhiteSpace(credential))
            throw new InvalidOperationException("Google credential missing");

        var settings = new GoogleJsonWebSignature.ValidationSettings
        {
            Audience = new[] { clientId }
        };

        var payload = await GoogleJsonWebSignature.ValidateAsync(credential, settings);
        if (!payload.EmailVerified)
            throw new UnauthorizedAccessException("Google email is not verified.");
        if (string.IsNullOrWhiteSpace(payload.Email))
            throw new InvalidOperationException("Google account email missing.");

        // payload.Subject = "sub"
        var displayName = payload.Name ?? payload.Email ?? "User";

        return new GoogleUserInfo(payload.Subject, payload.Email!, displayName);
    }
}
