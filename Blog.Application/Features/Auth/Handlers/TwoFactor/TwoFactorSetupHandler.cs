using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Common;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Common.Exceptions;
using Blog.Application.Common.Security;
using Blog.Application.Features.Auth.Contracts.TwoFactor;
using Blog.Domain.Entities;
using Blog.Application.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Blog.Application.Features.Auth.Handlers.TwoFactor;

public interface ITwoFactorSetupHandler
{
    Task<TwoFactorSetupResponse> Handle(CancellationToken ct);
}

public sealed class TwoFactorSetupHandler : ITwoFactorSetupHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;
    private readonly IClientContext _client;
    private readonly SecurityOptions _security;

    public TwoFactorSetupHandler(
        IAppDbContext db,
        ICurrentUser currentUser,
        IClientContext client,
        IOptions<SecurityOptions> securityOptions)
    {
        _db = db;
        _currentUser = currentUser;
        _client = client;
        _security = securityOptions.Value;
    }

    public async Task<TwoFactorSetupResponse> Handle(CancellationToken ct)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            throw new ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "Authentication required.");

        var user = await _db.Users.FirstAsync(x => x.Id == _currentUser.UserId.Value, ct);

        var secret = TotpProvider.GenerateSecret();
        user.TwoFactorSecret = secret;
        user.TwoFactorEnabled = false;

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.Id,
            Action = "2fa_setup_started",
            IpAddress = _client.IpAddress,
            UserAgent = _client.UserAgent
        });

        await _db.SaveChangesAsync(ct);

        var otpUrl = TotpProvider.BuildOtpAuthUri(_security.TwoFactorIssuer, user.Email, secret);
        return new TwoFactorSetupResponse(otpUrl);
    }
}
