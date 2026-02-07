using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Blog.Api.Hubs;

[Authorize(Roles = "Admin")]
public sealed class PostViewsHub : Hub
{
}
