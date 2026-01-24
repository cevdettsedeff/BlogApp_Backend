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

        var settings = new GoogleJsonWebSignature.ValidationSettings
        {
            Audience = new[] { clientId }
        };

        var payload = await GoogleJsonWebSignature.ValidateAsync(credential, settings);

        // payload.Subject = "sub"
        var displayName = payload.Name ?? payload.Email ?? "User";

        return new GoogleUserInfo(payload.Subject, payload.Email!, displayName);
    }
}
