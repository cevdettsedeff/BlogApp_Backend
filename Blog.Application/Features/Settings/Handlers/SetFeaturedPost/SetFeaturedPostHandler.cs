using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Settings.Contracts.SetFeaturedPost;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Settings.Handlers.SetFeaturedPost;

public sealed class SetFeaturedPostHandler : ISetFeaturedPostHandler
{
    private readonly IAppDbContext _db;
    public SetFeaturedPostHandler(IAppDbContext db) => _db = db;

    public async Task<SetFeaturedPostResponse> Handle(SetFeaturedPostRequest request, CancellationToken ct)
    {
        if (request.FeaturedPostId.HasValue)
        {
            var postExists = await _db.Posts.AnyAsync(x => x.Id == request.FeaturedPostId.Value, ct);
            if (!postExists) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.PostNotFound, "Post not found.");
        }

        var s = await _db.SiteSettings.FirstOrDefaultAsync(ct);
        if (s is null) throw new Blog.Application.Common.Exceptions.ApiException(500, Blog.Application.Common.Exceptions.ErrorCodes.SettingsNotInitialized, "Settings not initialized.");

        s.FeaturedPostId = request.FeaturedPostId;
        await _db.SaveChangesAsync(ct);

        return new SetFeaturedPostResponse(true);
    }
}
