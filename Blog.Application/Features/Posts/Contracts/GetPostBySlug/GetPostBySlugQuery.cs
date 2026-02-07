namespace Blog.Application.Features.Posts.Contracts.GetPostBySlug
{
    public sealed record GetPostBySlugQuery(string Slug, Blog.Domain.Enums.LanguageCode Language);
}
