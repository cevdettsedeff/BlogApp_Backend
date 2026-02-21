using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.PasswordReset;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Auth.Handlers.PasswordReset;

public interface IResetPasswordHandler
{
    Task<ResetPasswordResponse> Handle(ResetPasswordRequest request, CancellationToken ct);
}

public sealed class ResetPasswordHandler : IResetPasswordHandler
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IClock _clock;
    private readonly IClientContext _client;

    public ResetPasswordHandler(IAppDbContext db, IPasswordHasher hasher, IClock clock, IClientContext client)
    {
        _db = db;
        _hasher = hasher;
        _clock = clock;
        _client = client;
    }

    public async Task<ResetPasswordResponse> Handle(ResetPasswordRequest request, CancellationToken ct)
    {
        var tokenHash = TokenHash(request.Token);
        var now = _clock.UtcNow;

        var token = await _db.UserPasswordResetTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

        if (token is null || token.IsUsed || token.IsExpired(now))
            throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.InvalidToken, "Invalid token.");

        token.UsedAt = now;

        var user = await _db.Users.FirstAsync(x => x.Id == token.UserId, ct);
        user.PasswordHash = _hasher.Hash(request.NewPassword);
        user.AccessFailedCount = 0;
        user.LockoutEndAt = null;

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.Id,
            Action = "password_reset_completed",
            IpAddress = _client.IpAddress,
            UserAgent = _client.UserAgent
        });

        await _db.SaveChangesAsync(ct);
        return new ResetPasswordResponse(true);
    }

    private static string TokenHash(string raw)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}
