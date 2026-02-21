using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.EmailVerification;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Auth.Handlers.EmailVerification;

public interface IVerifyEmailHandler
{
    Task<VerifyEmailResponse> Handle(VerifyEmailRequest request, CancellationToken ct);
}

public sealed class VerifyEmailHandler : IVerifyEmailHandler
{
    private readonly IAppDbContext _db;
    private readonly IClock _clock;
    private readonly IClientContext _client;

    public VerifyEmailHandler(IAppDbContext db, IClock clock, IClientContext client)
    {
        _db = db;
        _clock = clock;
        _client = client;
    }

    public async Task<VerifyEmailResponse> Handle(VerifyEmailRequest request, CancellationToken ct)
    {
        var tokenHash = TokenHash(request.Token);
        var now = _clock.UtcNow;

        var token = await _db.UserEmailVerificationTokens
            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);

        if (token is null || token.IsUsed || token.IsExpired(now))
            throw new Blog.Application.Common.Exceptions.ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.InvalidToken, "Invalid token.");

        token.UsedAt = now;

        var user = await _db.Users.FirstAsync(x => x.Id == token.UserId, ct);
        if (user.EmailVerifiedAt is null)
            user.EmailVerifiedAt = now;

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.Id,
            Action = "email_verified",
            IpAddress = _client.IpAddress,
            UserAgent = _client.UserAgent
        });

        await _db.SaveChangesAsync(ct);
        return new VerifyEmailResponse(true);
    }

    private static string TokenHash(string raw)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}
