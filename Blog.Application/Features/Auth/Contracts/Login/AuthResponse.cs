using Blog.Application.Features.Auth.Contracts.Me;

namespace Blog.Application.Features.Auth.Contracts.Login
{
    public sealed record AuthResponse(
        string AccessToken,
        string RefreshToken,
        DateTimeOffset ExpiresAt,
        MeDto User
    );
}
