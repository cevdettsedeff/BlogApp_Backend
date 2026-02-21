namespace Blog.Application.Common.Exceptions;

public sealed class ApiException : Exception
{
    public int StatusCode { get; }
    public string Code { get; }
    public IReadOnlyList<ApiExceptionFieldError>? Errors { get; }

    public ApiException(
        int statusCode,
        string code,
        string message,
        IReadOnlyList<ApiExceptionFieldError>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Code = code;
        Errors = errors;
    }
}

public sealed record ApiExceptionFieldError(string Field, string Message);
