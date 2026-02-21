namespace Blog.Api.Common;

public sealed record ApiErrorResponse(
    string Message,
    string Code,
    string CorrelationId,
    IReadOnlyList<ApiFieldError>? Errors = null);

public sealed record ApiFieldError(string Field, string Message);
