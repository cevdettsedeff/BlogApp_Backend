namespace Blog.Application.Abstractions.Auth;

public sealed record GoogleUserInfo(string ProviderUserId, string Email, string DisplayName);

public interface IGoogleAuthService
{
    Task<GoogleUserInfo> ValidateIdTokenAsync(string credential, CancellationToken ct);
}
