using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.EmailVerification;
using Blog.Application.Options;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Blog.Application.Features.Auth.Handlers.EmailVerification;

public interface IRequestEmailVerificationHandler
{
    Task<RequestEmailVerificationResponse> Handle(RequestEmailVerificationRequest request, CancellationToken ct);
}

public sealed class RequestEmailVerificationHandler : IRequestEmailVerificationHandler
{
    private readonly IAppDbContext _db;
    private readonly IClock _clock;
    private readonly IClientContext _client;
    private readonly SecurityOptions _security;

    public RequestEmailVerificationHandler(
        IAppDbContext db,
        IClock clock,
        IClientContext client,
        IOptions<SecurityOptions> securityOptions)
    {
        _db = db;
        _clock = clock;
        _client = client;
        _security = securityOptions.Value;
    }

    public async Task<RequestEmailVerificationResponse> Handle(RequestEmailVerificationRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        if (user is null)
            return new RequestEmailVerificationResponse(true);

        if (user.EmailVerifiedAt is not null)
            return new RequestEmailVerificationResponse(true);

        var raw = GenerateToken();
        var hash = TokenHash(raw);

        _db.UserEmailVerificationTokens.Add(new UserEmailVerificationToken
        {
            UserId = user.Id,
            TokenHash = hash,
            ExpiresAt = _clock.UtcNow.AddMinutes(_security.EmailVerificationTokenMinutes)
        });

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.Id,
            Action = "email_verification_requested",
            IpAddress = _client.IpAddress,
            UserAgent = _client.UserAgent
        });

        await _db.SaveChangesAsync(ct);

        // NOTE: production'da token email ile gönderilmeli.
        return new RequestEmailVerificationResponse(true);
    }

    private static string GenerateToken()
    {
        var bytes = new byte[32];
        System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes);
    }

    private static string TokenHash(string raw)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }
}
