using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Auth.Contracts.Login;
using Blog.Application.Features.Auth.Contracts.Me;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Auth.Handlers;

public interface ILoginHandler
{
    Task<AuthResponse> Handle(LoginRequest request, CancellationToken ct);
}

public sealed class LoginHandler : ILoginHandler
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly IClock _clock;

    public LoginHandler(IAppDbContext db, IPasswordHasher hasher, ITokenService tokens, IClock clock)
    {
        _db = db;
        _hasher = hasher;
        _tokens = tokens;
        _clock = clock;
    }

    public async Task<AuthResponse> Handle(LoginRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        if (user is null)
            throw new InvalidOperationException("Invalid credentials.");

        // Google ile açılmış hesaplarda PasswordHash null olabilir (sen öyle yaparsan)
        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            throw new InvalidOperationException("This account uses Google sign-in.");

        if (!_hasher.Verify(request.Password, user.PasswordHash))
            throw new InvalidOperationException("Invalid credentials.");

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
        return Convert.ToHexString(hash); // 64 chars
    }
}
