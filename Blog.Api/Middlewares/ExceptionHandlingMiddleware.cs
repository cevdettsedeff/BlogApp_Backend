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
        catch (ValidationException ex)
        {
            await Write(context, HttpStatusCode.BadRequest, new
            {
                message = "Validation failed.",
                errors = ex.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            await Write(context, HttpStatusCode.Unauthorized, new { message = ex.Message });
        }
        catch (NotFoundException ex)
        {
            await Write(context, HttpStatusCode.NotFound, new { message = ex.Message });
        }
        catch (ConflictException ex)
        {
            await Write(context, HttpStatusCode.Conflict, new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            // Geçiş dönemi: custom exception'a geçene kadar 400
            await Write(context, HttpStatusCode.BadRequest, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

            if (_environment.IsDevelopment())
            {
                await Write(context, HttpStatusCode.InternalServerError, new
                {
                    message = ex.Message,
                    exceptionType = ex.GetType().Name
                });
                return;
            }

            await Write(context, HttpStatusCode.InternalServerError, new { message = "Unexpected error." });
        }
    }

    private static async Task Write(HttpContext ctx, HttpStatusCode code, object payload)
    {
        ctx.Response.ContentType = "application/json";
        ctx.Response.StatusCode = (int)code;

        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await ctx.Response.WriteAsync(json);
    }
}
