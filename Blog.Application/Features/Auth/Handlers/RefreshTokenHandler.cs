using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.Login;
using Blog.Application.Features.Auth.Contracts.Me;
using Blog.Application.Features.Auth.Contracts.RefreshToken;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Auth.Handlers;

public interface IRefreshTokenHandler
{
    Task<AuthResponse> Handle(RefreshTokenRequest request, CancellationToken ct);
}

public sealed class RefreshTokenHandler : IRefreshTokenHandler
{
    private readonly IAppDbContext _db;
    private readonly ITokenService _tokens;
    private readonly IClock _clock;

    public RefreshTokenHandler(IAppDbContext db, ITokenService tokens, IClock clock)
    {
        _db = db;
        _tokens = tokens;
        _clock = clock;
    }

    public async Task<AuthResponse> Handle(RefreshTokenRequest request, CancellationToken ct)
    {
        var now = _clock.UtcNow;

        var tokenHash = TokenHash(request.RefreshToken);

        var rt = await _db.UserRefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

        if (rt is null || rt.IsRevoked || rt.IsExpired(now))
            throw new InvalidOperationException("Invalid refresh token.");

        // rotate: eski token revoke
        rt.RevokedAt = now;

        var user = await _db.Users.FirstAsync(x => x.Id == rt.UserId, ct);

        var (access, expiresAt) = _tokens.CreateAccessToken(user);

        var newRefreshRaw = _tokens.CreateRefreshToken();
        var newRefreshHash = TokenHash(newRefreshRaw);

        _db.UserRefreshTokens.Add(new Blog.Domain.Entities.UserRefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefreshHash,
            ExpiresAt = now.AddDays(30)
        });

        await _db.SaveChangesAsync(ct);

        return new AuthResponse(
            access,
            newRefreshRaw,
            expiresAt,
            new MeDto(user.Id, user.DisplayName, user.Email, user.Role.ToString(), user.LinkedInUrl, user.InstagramUrl)
        );
    }

    private static string TokenHash(string raw)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}
