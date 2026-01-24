namespace Blog.Application.Features.Posts.Contracts.CreatePost
{
    public sealed record CreatePostResponse(
        Guid Id,
        string Slug
    );
}
