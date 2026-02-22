using Blog.Application.Contracts.Paging;

namespace Blog.Application.Features.Users.Contracts.AdminListUsers;

public sealed record AdminListUsersQuery(
    string? Query,
    string? Role,
    PagedRequest Paging
);
