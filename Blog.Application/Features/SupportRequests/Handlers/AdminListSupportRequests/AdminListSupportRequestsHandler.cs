using Blog.Application.Abstractions.Persistence;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.SupportRequests.Contracts.AdminListSupportRequests;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.SupportRequests.Handlers.AdminListSupportRequests;

public sealed class AdminListSupportRequestsHandler : IAdminListSupportRequestsHandler
{
    private readonly IAppDbContext _db;

    public AdminListSupportRequestsHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResponse<AdminSupportRequestDto>> Handle(AdminListSupportRequestsQuery query, CancellationToken ct)
    {
        var page = query.Paging.Page;
        var size = query.Paging.PageSize;

        var baseQ = _db.UserSupportRequests
            .AsNoTracking();

        var total = await baseQ.CountAsync(ct);

        var items = await baseQ
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new AdminSupportRequestDto(
                x.Id,
                x.UserId,
                x.User.DisplayName,
                x.User.Email,
                x.Subject,
                x.Content,
                x.Status,
                x.CreatedAt
            ))
            .ToListAsync(ct);

        return new PagedResponse<AdminSupportRequestDto>(items, page, size, total);
    }
}

