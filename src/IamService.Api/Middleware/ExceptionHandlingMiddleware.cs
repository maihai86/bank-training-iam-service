using System.Text.Json;
using FluentValidation;
using IamService.Domain.Exceptions;

namespace IamService.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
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

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (statusCode, message, errors) = exception switch
        {
            ValidationException ve => (
                StatusCodes.Status400BadRequest,
                "Validation failed.",
                ve.Errors.Select(e => e.ErrorMessage).ToArray()),

            UserAlreadyExistsException => (
                StatusCodes.Status409Conflict,
                exception.Message,
                Array.Empty<string>()),

            InvalidCredentialsException => (
                StatusCodes.Status401Unauthorized,
                "Invalid credentials.",
                Array.Empty<string>()),

            MfaRequiredException mfa => (
                StatusCodes.Status202Accepted,
                "MFA verification required.",
                Array.Empty<string>()),

            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "Resource not found.",
                Array.Empty<string>()),

            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.",
                Array.Empty<string>())
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = statusCode,
            message,
            errors
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
    }
}
