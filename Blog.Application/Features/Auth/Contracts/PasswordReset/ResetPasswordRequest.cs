namespace Blog.Application.Features.Auth.Contracts.PasswordReset
{
    public sealed record ResetPasswordRequest(string Token, string NewPassword);
}
