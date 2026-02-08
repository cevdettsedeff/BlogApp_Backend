namespace Blog.Application.Features.About.Contracts.GetPublicAbout;

public sealed record PublicAboutMemberDto(
    Guid Id,
    string DisplayName,
    string Role,
    string? Bio,
    string? AvatarUrl,
    string? Email,
    string? LinkedInUrl,
    string? InstagramUrl,
    int PublishedPostCount
);
