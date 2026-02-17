using Blog.Application.Features.SupportRequests.Contracts.CreateSupportRequest;
using Blog.Application.Features.SupportRequests.Handlers.CreateSupportRequest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/support-requests")]
[Authorize]
public sealed class SupportRequestsController : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreateSupportRequestResponse>> Create(
        [FromServices] ICreateSupportRequestHandler handler,
        [FromBody] CreateSupportRequestRequest request,
        CancellationToken ct)
        => Ok(await handler.Handle(request, ct));
}

