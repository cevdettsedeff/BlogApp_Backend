using Blog.Domain.Enums;

namespace Blog.Application.Features.About.Contracts.GetPublicAbout;

public sealed record GetPublicAboutQuery(LanguageCode Language);
