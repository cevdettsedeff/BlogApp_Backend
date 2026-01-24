namespace Blog.Application.Features.Posts.Contracts.UpdatePost
{
    public sealed record UpdatePostResponse(
        Guid Id,
        string Slug
    );
}
