namespace Blog.Application.Features.Profile.Contracts.UpdateProfile
{
    public sealed record UpdateProfileRequest(
        string DisplayName,
        string Email,
        string? AvatarUrl
    );
}
