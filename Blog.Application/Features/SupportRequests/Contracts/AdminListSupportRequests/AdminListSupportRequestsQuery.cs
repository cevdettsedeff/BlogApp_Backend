using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.SupportRequests.Contracts.AdminListSupportRequests;

public sealed record AdminListSupportRequestsQuery(PagedRequest Paging);

