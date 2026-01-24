namespace Blog.Application.Features.Auth.Contracts.Me
{
    public sealed record MeDto(
        Guid Id,
        string DisplayName,
        string Email,
        string Role,
        string? LinkedInUrl,
        string? InstagramUrl
    );
}
