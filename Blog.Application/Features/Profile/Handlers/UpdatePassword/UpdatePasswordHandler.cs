using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Profile.Contracts.UpdatePassword;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Profile.Handlers.UpdatePassword;

public sealed class UpdatePasswordHandler : IUpdatePasswordHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _current;
    private readonly IPasswordHasher _hasher;

    public UpdatePasswordHandler(IAppDbContext db, ICurrentUser current, IPasswordHasher hasher)
    {
        _db = db;
        _current = current;
        _hasher = hasher;
    }

    public async Task<UpdatePasswordResponse> Handle(UpdatePasswordRequest request, CancellationToken ct)
    {
        if (!_current.IsAuthenticated || _current.UserId is null)
            throw new UnauthorizedAccessException("Authentication required.");

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == _current.UserId.Value, ct);
        if (user is null) throw new InvalidOperationException("User not found.");

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            throw new InvalidOperationException("This account uses Google sign-in.");

        if (!_hasher.Verify(request.CurrentPassword, user.PasswordHash))
            throw new InvalidOperationException("Current password is incorrect.");

        user.PasswordHash = _hasher.Hash(request.NewPassword);
        await _db.SaveChangesAsync(ct);

        return new UpdatePasswordResponse(true);
    }
}
