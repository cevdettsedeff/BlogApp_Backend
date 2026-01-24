using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Posts.Contracts.GetPostById;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Posts.Handlers.GetPostById;

public sealed class GetPostByIdHandler : IGetPostByIdHandler
{
    private readonly IAppDbContext _db;
    public GetPostByIdHandler(IAppDbContext db) => _db = db;

    public async Task<AdminPostDetailDto> Handle(GetPostByIdQuery query, CancellationToken ct)
    {
        var post = await _db.Posts.AsNoTracking()
            .Where(p => p.Id == query.Id)
            .Select(p => new AdminPostDetailDto(
                p.Id,
                p.Title,
                p.Slug,
                p.Summary,
                p.Content,
                p.CoverImageUrl,
                p.Status.ToString(),
                p.CategoryId,
                p.Category.Name,
                p.AuthorId,
                p.Author.DisplayName,
                p.CreatedAt,
                p.PublishedAt
            ))
            .FirstOrDefaultAsync(ct);

        return post ?? throw new InvalidOperationException("Post not found.");
    }
}
