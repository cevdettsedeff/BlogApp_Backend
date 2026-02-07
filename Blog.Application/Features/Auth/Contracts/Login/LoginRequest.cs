namespace Blog.Application.Features.Auth.Contracts.Login
{
    public sealed record LoginRequest(
        string Email,
        string Password,
        string? TwoFactorCode
    );
}
