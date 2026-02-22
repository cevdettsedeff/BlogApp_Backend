using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Notifications;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.Login;
using Blog.Application.Features.Auth.Contracts.Me;
using Blog.Application.Features.Auth.Contracts.Realtime;
using Blog.Domain.Entities;
using Blog.Application.Common.Security;
using Blog.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Blog.Application.Options;

namespace Blog.Application.Features.Auth.Handlers;

public interface ILoginHandler
{
    Task<AuthResult> Handle(LoginRequest request, CancellationToken ct);
}

public sealed class LoginHandler : ILoginHandler
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly IClock _clock;
    private readonly IClientContext _client;
    private readonly SecurityOptions _security;
    private readonly IRealtimeNotifier _notifier;

    public LoginHandler(
        IAppDbContext db,
        IPasswordHasher hasher,
        ITokenService tokens,
        IClock clock,
        IClientContext client,
        IOptions<SecurityOptions> securityOptions,
        IRealtimeNotifier notifier)
    {
        _db = db;
        _hasher = hasher;
        _tokens = tokens;
        _clock = clock;
        _client = client;
        _security = securityOptions.Value;
        _notifier = notifier;
    }

    public async Task<AuthResult> Handle(LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        if (user is null)
        {
            _db.AuditLogs.Add(new AuditLog
            {
                Action = "login_failed",
                IpAddress = _client.IpAddress,
                UserAgent = _client.UserAgent,
                Data = $"email={email}"
            });
            await _db.SaveChangesAsync(ct);
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.InvalidCredentials, "Invalid credentials.");
        }

        if (user.LockoutEndAt.HasValue && user.LockoutEndAt.Value > _clock.UtcNow)
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.AccountLocked, "Account locked. Try later.");

        // Google ile açılmış hesaplarda PasswordHash null olabilir (sen öyle yaparsan)
        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.GoogleSignInOnly, "This account uses Google sign-in.");

        if (!_hasher.Verify(request.Password, user.PasswordHash))
        {
            user.AccessFailedCount += 1;
            if (user.AccessFailedCount >= _security.Lockout.MaxFailedAttempts)
            {
                user.LockoutEndAt = _clock.UtcNow.AddMinutes(_security.Lockout.LockoutMinutes);
                user.AccessFailedCount = 0;
            }

            _db.AuditLogs.Add(new AuditLog
            {
                UserId = user.Id,
                Action = "login_failed",
                IpAddress = _client.IpAddress,
                UserAgent = _client.UserAgent
            });

            await _db.SaveChangesAsync(ct);
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.InvalidCredentials, "Invalid credentials.");
        }

        if (_security.RequireEmailVerified && user.EmailVerifiedAt is null)
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.EmailNotVerified, "Email not verified.");

        if (user.TwoFactorEnabled)
        {
            if (string.IsNullOrWhiteSpace(request.TwoFactorCode))
                throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.TwoFactorRequired, "2FA code required.");
            if (string.IsNullOrWhiteSpace(user.TwoFactorSecret) ||
                !TotpProvider.VerifyCode(user.TwoFactorSecret, request.TwoFactorCode))
                throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.TwoFactorInvalid, "Invalid 2FA code.");
        }

        user.AccessFailedCount = 0;
        user.LockoutEndAt = null;
        user.LastLoginAt = _clock.UtcNow;

        var (access, expiresAt) = _tokens.CreateAccessToken(user);

        var refreshRaw = _tokens.CreateRefreshToken();
        var refreshHash = TokenHash(refreshRaw);

        _db.UserRefreshTokens.Add(new UserRefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAt = _clock.UtcNow.AddDays(_security.RefreshTokenDays),
            CreatedByIp = _client.IpAddress,
            CreatedByUa = _client.UserAgent
        });

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.Id,
            Action = "login_success",
            IpAddress = _client.IpAddress,
            UserAgent = _client.UserAgent
        });

        await _db.SaveChangesAsync(ct);
        await _notifier.NotifyUserLoggedInAsync(
            new UserLoggedInNotification(
                user.Id,
                user.DisplayName,
                user.Email,
                user.Role.ToString(),
                user.LastLoginAt ?? _clock.UtcNow),
            ct);

        var authorId = await _db.AuthorProfiles
            .Where(x => x.UserId == user.Id)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(ct);

        return new AuthResult(
            access,
            refreshRaw,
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

    private static string TokenHash(string raw)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(raw);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash); // 64 chars
    }
}
