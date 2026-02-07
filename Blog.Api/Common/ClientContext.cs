using Blog.Application.Abstractions.Common;

namespace Blog.Api.Common
{
    public sealed class ClientContext : IClientContext
    {
        private readonly IHttpContextAccessor _http;

        public ClientContext(IHttpContextAccessor http)
        {
            _http = http;
        }

        public string? IpAddress
            => _http.HttpContext?.Connection?.RemoteIpAddress?.ToString();

        public string? UserAgent
            => _http.HttpContext?.Request?.Headers["User-Agent"].ToString();
    }
}
