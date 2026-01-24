using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.GoogleLogin;
using Blog.Application.Features.Auth.Contracts.Login;
using Blog.Application.Features.Auth.Contracts.Me;
using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Auth.Handlers;

public interface IGoogleLoginHandler
{
    Task<AuthResponse> Handle(GoogleLoginRequest request, CancellationToken ct);
}

public sealed class GoogleLoginHandler : IGoogleLoginHandler
{
    private const string ProviderName = "Google";

    private readonly IAppDbContext _db;
    private readonly IGoogleAuthService _google;
    private readonly ITokenService _tokens;
    private readonly IClock _clock;

    public GoogleLoginHandler(IAppDbContext db, IGoogleAuthService google, ITokenService tokens, IClock clock)
    {
        _db = db;
        _google = google;
        _tokens = tokens;
        _clock = clock;
    }

    public async Task<AuthResponse> Handle(GoogleLoginRequest request, CancellationToken ct)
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
            // Email ile var olan user var mı?
            user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct)
                ?? new User
                {
                    DisplayName = info.DisplayName,
                    Email = email,
                    PasswordHash = "", // Google-only ise boş bırak (ya da nullable yap)
                    Role = UserRole.User
                };

            if (user.Id == Guid.Empty) // ekstra güvenlik gerekmez ama dursun
                user.Id = Guid.NewGuid();

            if (user.CreatedAt == default) { } // Auditable zaten set ediyor

            if (user.Id == default || !_db.Users.Any())
            {
                // noop
            }

            if (user.Email != email && user.Email != null)
            {
                // noop
            }

            // Eğer yeni user oluşturduysak ekle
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

        var (access, expiresAt) = _tokens.CreateAccessToken(user);

        var refreshRaw = _tokens.CreateRefreshToken();
        var refreshHash = TokenHash(refreshRaw);

        _db.UserRefreshTokens.Add(new UserRefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAt = _clock.UtcNow.AddDays(30)
        });

        await _db.SaveChangesAsync(ct);

        return new AuthResponse(
            access,
            refreshRaw,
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
