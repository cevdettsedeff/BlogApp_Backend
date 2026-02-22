using Blog.Application.Abstractions.Persistence;
using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Users.Contracts.AdminListUsers;
using Blog.Domain.Entities;
using Blog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Blog.Application.Features.Users.Handlers.AdminListUsers;

public sealed class AdminListUsersHandler : IAdminListUsersHandler
{
    private readonly IAppDbContext _db;

    public AdminListUsersHandler(IAppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResponse<AdminUserListItemDto>> Handle(AdminListUsersQuery query, CancellationToken ct)
    {
        var page = query.Paging.Page;
        var size = query.Paging.PageSize;
        var now = DateTimeOffset.UtcNow;

        IQueryable<User> users = _db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Query))
        {
            var q = query.Query.Trim().ToLowerInvariant();
            users = users.Where(u =>
                u.DisplayName.ToLower().Contains(q) ||
                u.Email.ToLower().Contains(q));
        }

        if (!string.IsNullOrWhiteSpace(query.Role) &&
            Enum.TryParse<UserRole>(query.Role, true, out var parsedRole))
        {
            users = users.Where(u => u.Role == parsedRole);
        }

        var totalCount = await users.CountAsync(ct);

        var items = await users
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(u => new AdminUserListItemDto(
                u.Id,
                u.DisplayName,
                u.Email,
                u.Role.ToString(),
                u.LockoutEndAt.HasValue && u.LockoutEndAt.Value > now ? "Banned" : "Active",
                u.CreatedAt,
                u.TwoFactorEnabled,
                u.LastLoginAt))
            .ToListAsync(ct);

        return new PagedResponse<AdminUserListItemDto>(items, page, size, totalCount);
    }
}
