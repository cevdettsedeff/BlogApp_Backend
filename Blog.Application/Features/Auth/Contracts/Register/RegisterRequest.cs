namespace Blog.Application.Features.Auth.Contracts.Register
{
    public sealed record RegisterRequest(
        string DisplayName,
        string Email,
        string Password
    );
}
