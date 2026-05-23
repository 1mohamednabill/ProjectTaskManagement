using System.Net;
using System.Text.Json;
using ProjectTaskManagement.Application.Common.Exceptions;
using ProjectTaskManagement.Application.Common.Models;
using ApiValidationException = ProjectTaskManagement.Application.Common.Exceptions.ValidationException;

namespace ProjectTaskManagement.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (status, message, errors) = ex switch
        {
            ApiValidationException v => (HttpStatusCode.BadRequest, "Validation failed.", v.Errors),
            NotFoundException nf => (HttpStatusCode.NotFound, nf.Message, (IDictionary<string, string[]>?)null),
            ForbiddenAccessException fa => (HttpStatusCode.Forbidden, fa.Message, null),
            AuthenticationException ae => (HttpStatusCode.Unauthorized, ae.Message, null),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Unauthorized.", null),
            _ => (HttpStatusCode.InternalServerError, _env.IsDevelopment() ? ex.Message : "An unexpected error occurred.", null)
        };

        if (status == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
        }
        else
        {
            _logger.LogWarning("Handled exception {Type}: {Message}", ex.GetType().Name, ex.Message);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;

        var response = ApiResponse<object>.Fail(message, errors);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}

public static class GlobalExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<GlobalExceptionMiddleware>();
}
