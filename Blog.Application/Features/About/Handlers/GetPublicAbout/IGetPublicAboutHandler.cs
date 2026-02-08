using Blog.Application.Features.About.Contracts.GetPublicAbout;

namespace Blog.Application.Features.About.Handlers.GetPublicAbout;

public interface IGetPublicAboutHandler
{
    Task<PublicAboutDto> Handle(GetPublicAboutQuery query, CancellationToken ct);
}
