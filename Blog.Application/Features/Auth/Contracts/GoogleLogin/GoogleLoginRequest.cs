namespace Blog.Application.Features.Auth.Contracts.GoogleLogin
{
    public sealed record GoogleLoginRequest(string Credential, string? TwoFactorCode);

}
