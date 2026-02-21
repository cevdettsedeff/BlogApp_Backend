using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Profile.Contracts.UpdateSocials;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Profile.Handlers.UpdateSocials;

public sealed class UpdateSocialsHandler : IUpdateSocialsHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _current;

    public UpdateSocialsHandler(IAppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    public async Task<UpdateSocialsResponse> Handle(UpdateSocialsRequest request, CancellationToken ct)
    {
        if (!_current.IsAuthenticated || _current.UserId is null)
            throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == _current.UserId.Value, ct);
        if (user is null) throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.UserNotFound, "User not found.");

        user.LinkedInUrl = request.LinkedInUrl;
        user.InstagramUrl = request.InstagramUrl;

        await _db.SaveChangesAsync(ct);
        return new UpdateSocialsResponse(true);
    }
}
