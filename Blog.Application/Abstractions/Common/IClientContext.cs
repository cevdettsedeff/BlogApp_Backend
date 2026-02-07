namespace Blog.Application.Abstractions.Common
{
    public interface IClientContext
    {
        string? IpAddress { get; }
        string? UserAgent { get; }
    }
}
