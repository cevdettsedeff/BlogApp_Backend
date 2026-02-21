using Blog.Application.Abstractions.Auth;
using Blog.Application.Abstractions.Notifications;
using Blog.Application.Abstractions.Persistence;
using Blog.Application.Features.SupportRequests.Contracts.CreateSupportRequest;
using Blog.Application.Features.SupportRequests.Contracts.Realtime;
using Blog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.SupportRequests.Handlers.CreateSupportRequest;

public sealed class CreateSupportRequestHandler : ICreateSupportRequestHandler
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _current;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public CreateSupportRequestHandler(IAppDbContext db, ICurrentUser current, IRealtimeNotifier realtimeNotifier)
    {
        _db = db;
        _current = current;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<CreateSupportRequestResponse> Handle(CreateSupportRequestRequest request, CancellationToken ct)
    {
        var userId = _current.UserId ?? throw new Blog.Application.Common.Exceptions.ApiException(401, Blog.Application.Common.Exceptions.ErrorCodes.AuthenticationRequired, "User is not authenticated.");

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId, ct)
            ?? throw new Blog.Application.Common.Exceptions.ApiException(404, Blog.Application.Common.Exceptions.ErrorCodes.UserNotFound, "User not found.");

        var entity = new UserSupportRequest
        {
            UserId = userId,
            Subject = request.Subject.Trim(),
            Content = request.Content.Trim(),
            Status = "Open"
        };

        _db.UserSupportRequests.Add(entity);
        await _db.SaveChangesAsync(ct);

        await _realtimeNotifier.NotifySupportRequestCreatedAsync(
            new SupportRequestCreatedNotification(
                entity.Id,
                user.Id,
                user.DisplayName,
                user.Email,
                entity.Subject,
                entity.CreatedAt
            ),
            ct
        );

        return new CreateSupportRequestResponse(entity.Id, true);
    }
}

