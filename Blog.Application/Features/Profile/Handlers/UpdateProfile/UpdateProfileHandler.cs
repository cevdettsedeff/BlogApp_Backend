using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Profile.Contracts.UpdateProfile;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Profile.Handlers.UpdateProfile;

public sealed class UpdateProfileHandler : IUpdateProfileHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _current;

    public UpdateProfileHandler(IAppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    public async Task<UpdateProfileResponse> Handle(UpdateProfileRequest request, CancellationToken ct)
    {
        if (!_current.IsAuthenticated || _current.UserId is null)
            throw new UnauthorizedAccessException("Authentication required.");

        var displayName = request.DisplayName.Trim();
        var email = request.Email.Trim().ToLowerInvariant();

        var emailTaken = await _db.Users.AnyAsync(x => x.Email == email && x.Id != _current.UserId.Value, ct);
        if (emailTaken) throw new InvalidOperationException("Email already in use.");

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == _current.UserId.Value, ct);
        if (user is null) throw new InvalidOperationException("User not found.");

        user.DisplayName = displayName;
        user.Email = email;
        user.AvatarUrl = string.IsNullOrWhiteSpace(request.AvatarUrl) ? null : request.AvatarUrl.Trim();

        await _db.SaveChangesAsync(ct);
        return new UpdateProfileResponse(true);
    }
}
