namespace Blog.Application.Features.Profile.Contracts.GetProfile
{
    public sealed record ProfileDto(
        Guid Id,
        string DisplayName,
        string Email,
        string Role,
        string? LinkedInUrl,
        string? InstagramUrl,
        string? AvatarUrl
    );
}
