namespace Blog.Application.Features.Posts.Contracts.CreatePost
{
    public sealed record CreatePostRequest(
        string Title,
        string Summary,
        string Content,
        Guid CategoryId,
        Guid AuthorId,
        string? CoverImageUrl,
        string? Language
    );
}
