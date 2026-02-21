using System.Text.Json;

namespace Blog.Api.Contracts.Logging;

public sealed class ClientLogBatchRequest
{
    public List<ClientLogEntry> Logs { get; set; } = new();
}

public sealed class ClientLogEntry
{
    public string Level { get; set; } = "info";
    public string Message { get; set; } = string.Empty;
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
    public string? CorrelationId { get; set; }
    public string? Url { get; set; }
    public string? UserAgent { get; set; }
    public JsonElement? Meta { get; set; }
}

