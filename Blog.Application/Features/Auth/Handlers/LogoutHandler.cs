using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.Logout;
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

    public LogoutHandler(IAppDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task<LogoutResponse> Handle(LogoutRequest request, CancellationToken ct)
    {
        var tokenHash = TokenHash(request.RefreshToken);

        var rt = await _db.UserRefreshTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

        if (rt is null)
            return new LogoutResponse(true); // idempotent

        if (rt.RevokedAt is null)
            rt.RevokedAt = _clock.UtcNow;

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
