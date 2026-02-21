using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Exceptions;
using Blog.Application.Common.Security;
using Blog.Application.Features.Auth.Contracts.TwoFactor;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Auth.Handlers.TwoFactor;

public interface ITwoFactorDisableHandler
{
    Task<bool> Handle(TwoFactorDisableRequest request, CancellationToken ct);
}

public sealed class TwoFactorDisableHandler : ITwoFactorDisableHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IClientContext _client;

    public TwoFactorDisableHandler(IAppDbContext db, ICurrentUser currentUser, IClientContext client)
    {
        _db = db;
        _currentUser = currentUser;
        _client = client;
    }

    public async Task<bool> Handle(TwoFactorDisableRequest request, CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var user = await _db.Users.FirstAsync(x => x.Id == _currentUser.UserId.Value, ct);

        if (string.IsNullOrWhiteSpace(user.TwoFactorSecret))
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.TwoFactorNotInitialized, "2FA not initialized.");

        if (!TotpProvider.VerifyCode(user.TwoFactorSecret, request.Code))
            throw new ApiException(400, Blog.Application.Common.Exceptions.ErrorCodes.TwoFactorInvalid, "Invalid 2FA code.");

        user.TwoFactorEnabled = false;
        user.TwoFactorSecret = null;

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.Id,
            Action = "2fa_disabled",
            IpAddress = _client.IpAddress,
            UserAgent = _client.UserAgent
        });

        await _db.SaveChangesAsync(ct);
        return true;
    }
}
