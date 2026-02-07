using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.Logout;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Auth.Handlers;

public interface ILogoutHandler
{
    Task<LogoutResponse> Handle(LogoutRequest request, CancellationToken ct);
}

public sealed class LogoutHandler : ILogoutHandler
{
    private readonly IAppDbContext _db;
    private readonly IClock _clock;
    private readonly IClientContext _client;

    public LogoutHandler(IAppDbContext db, IClock clock, IClientContext client)
    {
        _db = db;
        _clock = clock;
        _client = client;
    }

    public async Task<LogoutResponse> Handle(LogoutRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return new LogoutResponse(true);

        var tokenHash = TokenHash(request.RefreshToken);

        var rt = await _db.UserRefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

        if (rt is null)
            return new LogoutResponse(true); // idempotent

        if (rt.RevokedAt is null)
        {
            rt.RevokedAt = _clock.UtcNow;
            rt.RevokedByIp = _client.IpAddress;
            rt.RevokedByUa = _client.UserAgent;
        }

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = rt.UserId,
            Action = "logout",
            IpAddress = _client.IpAddress,
            UserAgent = _client.UserAgent
        });

        await _db.SaveChangesAsync(ct);
        return new LogoutResponse(true);
    }

    private static string TokenHash(string raw)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}
