using Blog.Application.Contracts.Paging;
using Blog.Application.Features.Users.Contracts.AdminListUsers;
using Blog.Application.Features.Users.Handlers.AdminListUsers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public sealed class AdminUsersController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<AdminUserListItemDto>>> List(
        [FromServices] IAdminListUsersHandler handler,
        [FromQuery] string? q = null,
        [FromQuery] string? role = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var safePage = page > 0 ? page : 1;
        var safePageSize = pageSize > 0 ? Math.Min(pageSize, 100) : 20;

        var result = await handler.Handle(
            new AdminListUsersQuery(q, role, new PagedRequest(safePage, safePageSize)),
            ct);

        return Ok(result);
    }
}
