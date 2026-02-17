using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Profile.Contracts.GetProfile;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Profile.Handlers.GetProfile;

public sealed class GetProfileHandler : IGetProfileHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _current;

    public GetProfileHandler(IAppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    public async Task<ProfileDto> Handle(GetProfileQuery query, CancellationToken ct)
    {
        if (!_current.IsAuthenticated || _current.UserId is null)
            throw new UnauthorizedAccessException("Authentication required.");

        var user = await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == _current.UserId.Value, ct);

        if (user is null) throw new InvalidOperationException("User not found.");

        return new ProfileDto(
            user.Id,
            user.DisplayName,
            user.Email,
            user.Role.ToString(),
            user.LinkedInUrl,
            user.InstagramUrl,
            user.AvatarUrl);
    }
}
