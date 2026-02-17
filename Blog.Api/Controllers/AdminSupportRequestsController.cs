using Blog.Application.Contracts.Paging;
using Blog.Application.Features.SupportRequests.Contracts.AdminListSupportRequests;
using Blog.Application.Features.SupportRequests.Handlers.AdminListSupportRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/admin/support-requests")]
[Authorize(Roles = "Admin")]
public sealed class AdminSupportRequestsController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<AdminSupportRequestDto>>> List(
        [FromServices] IAdminListSupportRequestsHandler handler,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await handler.Handle(new AdminListSupportRequestsQuery(new PagedRequest(page, pageSize)), ct));
}

