namespace Blog.Application.Features.Posts.Contracts.UpdatePost
{
    public sealed record UpdatePostRequest(
        string Title,
        string Summary,
        string Content,
        Guid CategoryId,
        string? CoverImageUrl,
        string? Language
    );
}
