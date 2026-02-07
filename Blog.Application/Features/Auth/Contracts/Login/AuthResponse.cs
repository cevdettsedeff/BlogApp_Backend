using Blog.Application.Features.Auth.Contracts.Me;

namespace Blog.Application.Features.Auth.Contracts.Login
{
    public sealed record AuthResponse(
        string AccessToken,
        DateTimeOffset ExpiresAt,
        MeDto User
    );

    public sealed record AuthResult(
        string AccessToken,
        string RefreshToken,
        DateTimeOffset ExpiresAt,
        MeDto User
    );
}
