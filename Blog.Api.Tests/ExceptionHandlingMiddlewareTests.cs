using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Text.Json;
using Blog.Api.Middlewares;
using Blog.Application.Common.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Blog.Api.Tests;

public sealed class ExceptionHandlingMiddlewareTests
{
    [Fact]
    public async Task Returns_Deterministic_ApiError_For_ApiException()
    {
        var middleware = new ExceptionHandlingMiddleware(
            NullLogger<ExceptionHandlingMiddleware>.Instance,
            new TestHostEnvironment { EnvironmentName = Environments.Production });

        var context = new DefaultHttpContext();
        context.TraceIdentifier = "corr-123";
        var stream = new MemoryStream();
        context.Response.Body = stream;

        await middleware.InvokeAsync(context, _ =>
            throw new ApiException(
                409,
                ErrorCodes.EmailAlreadyInUse,
                "Email already in use."));

        Assert.Equal((int)HttpStatusCode.Conflict, context.Response.StatusCode);
        stream.Position = 0;
        using var doc = await JsonDocument.ParseAsync(stream);
        var root = doc.RootElement;

        Assert.Equal(ErrorCodes.EmailAlreadyInUse, root.GetProperty("code").GetString());
        Assert.Equal("Email already in use.", root.GetProperty("message").GetString());
        Assert.Equal("corr-123", root.GetProperty("correlationId").GetString());
    }

    [Fact]
    public async Task Returns_ValidationFailed_With_FieldErrors()
    {
        var middleware = new ExceptionHandlingMiddleware(
            NullLogger<ExceptionHandlingMiddleware>.Instance,
            new TestHostEnvironment { EnvironmentName = Environments.Production });

        var context = new DefaultHttpContext();
        context.TraceIdentifier = "corr-validation";
        var stream = new MemoryStream();
        context.Response.Body = stream;

        var validation = new ValidationException(new[]
        {
            new ValidationFailure("email", "Email is required.")
        });

        await middleware.InvokeAsync(context, _ => throw validation);

        Assert.Equal((int)HttpStatusCode.BadRequest, context.Response.StatusCode);
        stream.Position = 0;
        using var doc = await JsonDocument.ParseAsync(stream);
        var root = doc.RootElement;

        Assert.Equal(ErrorCodes.ValidationFailed, root.GetProperty("code").GetString());
        Assert.Equal("Validation failed.", root.GetProperty("message").GetString());
        Assert.Equal("corr-validation", root.GetProperty("correlationId").GetString());

        var errors = root.GetProperty("errors");
        Assert.Equal(JsonValueKind.Array, errors.ValueKind);
        Assert.Equal("email", errors[0].GetProperty("field").GetString());
        Assert.Equal("Email is required.", errors[0].GetProperty("message").GetString());
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;
        public string ApplicationName { get; set; } = "Blog.Api.Tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } =
            new Microsoft.Extensions.FileProviders.PhysicalFileProvider(AppContext.BaseDirectory);
    }
}
