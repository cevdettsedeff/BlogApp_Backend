using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Users.Contracts.AdminListUsers;

namespace Blog.Application.Features.Users.Handlers.AdminListUsers;

public interface IAdminListUsersHandler
{
    Task<PagedResponse<AdminUserListItemDto>> Handle(AdminListUsersQuery query, CancellationToken ct);
}
