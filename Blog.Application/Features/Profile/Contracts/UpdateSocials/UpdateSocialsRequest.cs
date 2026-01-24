namespace Blog.Application.Features.Profile.Contracts.UpdateSocials
{
    public sealed record UpdateSocialsRequest(
        string? LinkedInUrl,
        string? InstagramUrl
    );
}
