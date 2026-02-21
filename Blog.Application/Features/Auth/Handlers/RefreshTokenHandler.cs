using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.Login;
using Blog.Application.Features.Auth.Contracts.Me;
using Blog.Application.Features.Auth.Contracts.RefreshToken;
using Blog.Application.Common.Exceptions;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Blog.Application.Options;

namespace Blog.Application.Features.Auth.Handlers;

public interface IRefreshTokenHandler
{
    Task<AuthResult> Handle(RefreshTokenRequest request, CancellationToken ct);
}

public sealed class RefreshTokenHandler : IRefreshTokenHandler
{
    private readonly IAppDbContext _db;
    private readonly ITokenService _tokens;
    private readonly IClock _clock;
    private readonly IClientContext _client;
    private readonly SecurityOptions _security;

    public RefreshTokenHandler(
        IAppDbContext db,
        ITokenService tokens,
        IClock clock,
        IClientContext client,
        IOptions<SecurityOptions> securityOptions)
    {
        _db = db;
        _tokens = tokens;
        _clock = clock;
        _client = client;
        _security = securityOptions.Value;
    }

    public async Task<AuthResult> Handle(RefreshTokenRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.RefreshTokenRequired, "Refresh token required.");

        var now = _clock.UtcNow;
        var tokenHash = TokenHash(request.RefreshToken);

        var rt = await _db.UserRefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

        if (rt is null)
        {
            _db.AuditLogs.Add(new AuditLog
            {
                Action = "refresh_failed",
                IpAddress = _client.IpAddress,
                UserAgent = _client.UserAgent
            });
            await _db.SaveChangesAsync(ct);
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.InvalidRefreshToken, "Invalid refresh token.");
        }

        if (rt.IsRevoked)
        {
            if (!string.IsNullOrWhiteSpace(rt.ReplacedByTokenHash))
            {
                await RevokeAllForUser(rt.UserId, "refresh_reuse_detected", ct);
            }

            _db.AuditLogs.Add(new AuditLog
            {
                UserId = rt.UserId,
                Action = "refresh_failed",
                IpAddress = _client.IpAddress,
                UserAgent = _client.UserAgent
            });
            await _db.SaveChangesAsync(ct);
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.InvalidRefreshToken, "Invalid refresh token.");
        }

        if (rt.IsExpired(now))
        {
            _db.AuditLogs.Add(new AuditLog
            {
                UserId = rt.UserId,
                Action = "refresh_failed",
                IpAddress = _client.IpAddress,
                UserAgent = _client.UserAgent
            });
            await _db.SaveChangesAsync(ct);
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.InvalidRefreshToken, "Invalid refresh token.");
        }

        // rotate: eski token revoke
        rt.RevokedAt = now;
        rt.RevokedByIp = _client.IpAddress;
        rt.RevokedByUa = _client.UserAgent;

        var user = await _db.Users.FirstAsync(x => x.Id == rt.UserId, ct);

        var (access, expiresAt) = _tokens.CreateAccessToken(user);

        var newRefreshRaw = _tokens.CreateRefreshToken();
        var newRefreshHash = TokenHash(newRefreshRaw);

        rt.ReplacedByTokenHash = newRefreshHash;

        _db.UserRefreshTokens.Add(new UserRefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefreshHash,
            ExpiresAt = now.AddDays(_security.RefreshTokenDays),
            CreatedByIp = _client.IpAddress,
            CreatedByUa = _client.UserAgent
        });

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.Id,
            Action = "refresh_success",
            IpAddress = _client.IpAddress,
            UserAgent = _client.UserAgent
        });

        await _db.SaveChangesAsync(ct);

        var authorId = await _db.AuthorProfiles
            .Where(x => x.UserId == user.Id)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(ct);

        return new AuthResult(
            access,
            newRefreshRaw,
            expiresAt,
            new MeDto(
                user.Id,
                user.DisplayName,
                user.Email,
                user.Role.ToString(),
                authorId,
                user.LinkedInUrl,
                user.InstagramUrl,
                user.AvatarUrl)
        );
    }

    private async Task RevokeAllForUser(Guid userId, string reason, CancellationToken ct)
    {
        var now = _clock.UtcNow;
        var tokens = await _db.UserRefreshTokens
            .Where(x => x.UserId == userId && !x.IsRevoked)
            .ToListAsync(ct);

        foreach (var t in tokens)
        {
            t.RevokedAt = now;
            t.RevokedByIp = _client.IpAddress;
            t.RevokedByUa = _client.UserAgent;
        }

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = userId,
            Action = reason,
            IpAddress = _client.IpAddress,
            UserAgent = _client.UserAgent
        });

        await _db.SaveChangesAsync(ct);
    }

    private static string TokenHash(string raw)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}
