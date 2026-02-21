using Blog.Api.Common;
using Blog.Application.Common.Exceptions;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace Blog.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware : IMiddleware
{
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (ApiException ex)
        {
            await Write(
                context,
                (HttpStatusCode)ex.StatusCode,
                ex.Message,
                ex.Code,
                ex.Errors?.Select(e => new ApiFieldError(e.Field, e.Message)).ToArray());
        }
        catch (ValidationException ex)
        {
            await Write(
                context,
                HttpStatusCode.BadRequest,
                "Validation failed.",
                Blog.Application.Common.Exceptions.ErrorCodes.ValidationFailed,
                ex.Errors.Select(e => new ApiFieldError(e.PropertyName, e.ErrorMessage)).ToArray());
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized request for {Method} {Path}", context.Request.Method, context.Request.Path);
            await Write(context, HttpStatusCode.Unauthorized, ex.Message, Blog.Application.Common.Exceptions.ErrorCodes.Unauthorized);
        }
        catch (KeyNotFoundException ex)
        {
            await Write(context, HttpStatusCode.NotFound, ex.Message, Blog.Application.Common.Exceptions.ErrorCodes.NotFound);
        }
        catch (NotFoundException ex)
        {
            await Write(context, HttpStatusCode.NotFound, ex.Message, Blog.Application.Common.Exceptions.ErrorCodes.NotFound);
        }
        catch (ConflictException ex)
        {
            await Write(context, HttpStatusCode.Conflict, ex.Message, Blog.Application.Common.Exceptions.ErrorCodes.Conflict);
        }
        catch (InvalidOperationException ex)
        {
            await Write(context, HttpStatusCode.BadRequest, ex.Message, Blog.Application.Common.Exceptions.ErrorCodes.InvalidOperation);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // Client aborted request; no response should be written.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

            if (_environment.IsDevelopment())
            {
                await Write(context, HttpStatusCode.InternalServerError, ex.Message, Blog.Application.Common.Exceptions.ErrorCodes.UnexpectedError);
                return;
            }

            await Write(context, HttpStatusCode.InternalServerError, "Unexpected error.", Blog.Application.Common.Exceptions.ErrorCodes.UnexpectedError);
        }
    }

    private static async Task Write(
        HttpContext ctx,
        HttpStatusCode code,
        string message,
        string errorCode,
        IReadOnlyList<ApiFieldError>? errors = null)
    {
        if (ctx.Response.HasStarted) return;

        ctx.Response.ContentType = "application/json";
        ctx.Response.StatusCode = (int)code;

        var payload = new ApiErrorResponse(
            Message: message,
            Code: errorCode,
            CorrelationId: ctx.TraceIdentifier,
            Errors: errors);

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await ctx.Response.WriteAsync(json);
    }
}
