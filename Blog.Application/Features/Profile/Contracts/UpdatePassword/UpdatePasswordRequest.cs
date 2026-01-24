namespace Blog.Application.Features.Profile.Contracts.UpdatePassword
{
    public sealed record UpdatePasswordRequest(
        string CurrentPassword,
        string NewPassword
    );
}
