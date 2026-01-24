using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.Profile.Contracts.UpdateEmail;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Profile.Handlers.UpdateEmail;

public sealed class UpdateEmailHandler : IUpdateEmailHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _current;

    public UpdateEmailHandler(IAppDbContext db, ICurrentUser current)
    {
        _db = db;
        _current = current;
    }

    public async Task<UpdateEmailResponse> Handle(UpdateEmailRequest request, CancellationToken ct)
    {
        if (!_current.IsAuthenticated || _current.UserId is null)
            throw new UnauthorizedAccessException("Authentication required.");

        var newEmail = request.NewEmail.Trim().ToLowerInvariant();

        var emailTaken = await _db.Users.AnyAsync(x => x.Email == newEmail && x.Id != _current.UserId.Value, ct);
        if (emailTaken) throw new InvalidOperationException("Email already in use.");

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == _current.UserId.Value, ct);
        if (user is null) throw new InvalidOperationException("User not found.");

        user.Email = newEmail;
        await _db.SaveChangesAsync(ct);

        return new UpdateEmailResponse(true);
    }
}
