namespace Blog.Application.Features.About.Contracts.GetPublicAbout;

public sealed record PublicAboutDto(
    string Title,
    string Description,
    IReadOnlyList<PublicAboutMemberDto> Authors,
    IReadOnlyList<PublicAboutMemberDto> Admins,
    PublicAboutContactDto Contact
);
