using Blog.Application.Contracts.Paging;
using Blog.Application.Features.SupportRequests.Contracts.AdminListSupportRequests;

namespace Blog.Application.Features.SupportRequests.Handlers.AdminListSupportRequests;

public interface IAdminListSupportRequestsHandler
{
    Task<PagedResponse<AdminSupportRequestDto>> Handle(AdminListSupportRequestsQuery query, CancellationToken ct);
}

