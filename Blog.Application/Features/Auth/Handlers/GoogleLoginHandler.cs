using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Notifications;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.GoogleLogin;
using Blog.Application.Features.Auth.Contracts.Login;
using Blog.Application.Features.Auth.Contracts.Me;
using Blog.Application.Features.Auth.Contracts.Realtime;
using Blog.Domain.Entities;
using Blog.Application.Common.Security;
using Blog.Application.Common.Exceptions;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Blog.Application.Options;

namespace Blog.Application.Features.Auth.Handlers;

public interface IGoogleLoginHandler
{
    Task<AuthResult> Handle(GoogleLoginRequest request, CancellationToken ct);
}

public sealed class GoogleLoginHandler : IGoogleLoginHandler
{
    private const string ProviderName = "Google";

    private readonly IAppDbContext _db;
    private readonly IGoogleAuthService _google;
    private readonly ITokenService _tokens;
    private readonly IClock _clock;
    private readonly IClientContext _client;
    private readonly SecurityOptions _security;
    private readonly IRealtimeNotifier _notifier;

    public GoogleLoginHandler(
        IAppDbContext db,
        IGoogleAuthService google,
        ITokenService tokens,
        IClock clock,
        IClientContext client,
        IOptions<SecurityOptions> securityOptions,
        IRealtimeNotifier notifier)
    {
        _db = db;
        _google = google;
        _tokens = tokens;
        _clock = clock;
        _client = client;
        _security = securityOptions.Value;
        _notifier = notifier;
    }

    public async Task<AuthResult> Handle(GoogleLoginRequest request, CancellationToken ct)
    {
        var info = await _google.ValidateIdTokenAsync(request.Credential, ct);
        var email = info.Email.Trim().ToLowerInvariant();

        // Provider kaydı var mı?
        var external = await _db.UserExternalLogins
            .Include(x => x.User)
            .FirstOrDefaultAsync(x =>
                x.Provider == ProviderName && x.ProviderUserId == info.ProviderUserId, ct);

        User user;
        if (external is not null)
        {
            user = external.User;
        }
        else
        {
            user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct)
                ?? new User
                {
                    DisplayName = info.DisplayName,
                    Email = email,
                    PasswordHash = "",
                    Role = UserRole.User,
                    EmailVerifiedAt = _clock.UtcNow
                };

            if (!await _db.Users.AnyAsync(x => x.Id == user.Id, ct))
                _db.Users.Add(user);

            _db.UserExternalLogins.Add(new UserExternalLogin
            {
                User = user,
                Provider = ProviderName,
                ProviderUserId = info.ProviderUserId,
                Email = email
            });

            await _db.SaveChangesAsync(ct);
        }

        if (user.EmailVerifiedAt is null)
            user.EmailVerifiedAt = _clock.UtcNow;

        if (user.TwoFactorEnabled)
        {
            if (string.IsNullOrWhiteSpace(request.TwoFactorCode))
                throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.TwoFactorRequired, "2FA code required.");
            if (string.IsNullOrWhiteSpace(user.TwoFactorSecret) ||
                !TotpProvider.VerifyCode(user.TwoFactorSecret, request.TwoFactorCode))
                throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.TwoFactorInvalid, "Invalid 2FA code.");
        }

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
            Action = "login_google",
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
        return Convert.ToHexString(hash);
    }
}
