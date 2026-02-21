using Blog.Api.Contracts.Logging;
using Blog.Api.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace Blog.Api.Controllers;

[ApiController]
[Route("api/logs/client")]
[AllowAnonymous]
[EnableRateLimiting("clientLogs")]
public sealed class ClientLogsController : ControllerBase
{
    [HttpPost]
    [RequestSizeLimit(64_000)]
    public ActionResult<object> Ingest(
        [FromBody] ClientLogBatchRequest request,
        [FromServices] IOptions<ClientLoggingOptions> options,
        [FromServices] ILogger<ClientLogsController> logger,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        if (request.Logs.Count == 0)
        {
            return Accepted(new { accepted = 0 });
        }

        var maxBatchSize = Math.Max(1, options.Value.MaxBatchSize);
        var acceptedCount = 0;

        foreach (var entry in request.Logs.Take(maxBatchSize))
        {
            var level = ParseLevel(entry.Level);
            var message = Truncate(entry.Message, options.Value.MaxMessageLength);
            var metaRaw = entry.Meta is { ValueKind: not System.Text.Json.JsonValueKind.Undefined }
                ? Truncate(entry.Meta.Value.GetRawText(), options.Value.MaxMetaLength)
                : null;

            HttpContext.RequestAborted.ThrowIfCancellationRequested();
            acceptedCount++;

            logger.Log(level,
                "ClientLog ClientTimestamp={ClientTimestamp} EventMessage={EventMessage} CorrelationId={CorrelationId} Url={Url} UserAgent={UserAgent} Meta={Meta}",
                entry.Timestamp,
                message,
                Truncate(entry.CorrelationId, 128),
                Truncate(entry.Url, 300),
                Truncate(entry.UserAgent, 300),
                metaRaw);
        }

        return Accepted(new { accepted = acceptedCount });
    }

    private static LogLevel ParseLevel(string? level)
    {
        return level?.Trim().ToLowerInvariant() switch
        {
            "debug" => LogLevel.Debug,
            "info" => LogLevel.Information,
            "warn" => LogLevel.Warning,
            "warning" => LogLevel.Warning,
            "error" => LogLevel.Error,
            _ => LogLevel.Information
        };
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value) || maxLength <= 0) return value;
        if (value.Length <= maxLength) return value;
        return $"{value[..maxLength]}...<truncated>";
    }
}
