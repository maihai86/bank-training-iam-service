using IamService.Application.Features.Authentication.Commands;
using IamService.Application.Features.PasswordReset.Commands;
using IamService.Application.Features.Registration.Commands;
using MediatR;

namespace IamService.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/auth").WithTags("Authentication");

        group.MapPost("/register", async (
            RegisterUserCommand command,
            ISender mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);
            return Results.Created($"/api/v1/users/{result.UserId}", result);
        })
        .RequireRateLimiting("auth-register")
        .WithName("RegisterUser");

        group.MapPost("/login", async (
            LoginRequest request,
            ISender mediator,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var command = new LoginCommand(
                request.Email,
                request.Password,
                httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                httpContext.Request.Headers.UserAgent,
                request.DeviceFingerprint);

            var result = await mediator.Send(command, ct);

            if (result.RequiresMfa)
                return Results.Accepted("/api/v1/mfa/verify", new { mfaToken = result.MfaToken });

            return Results.Ok(result);
        })
        .RequireRateLimiting("auth-login")
        .WithName("Login");

        group.MapPost("/logout", async (
            LogoutCommand command,
            ISender mediator,
            CancellationToken ct) =>
        {
            await mediator.Send(command, ct);
            return Results.NoContent();
        })
        .RequireAuthorization()
        .WithName("Logout");

        group.MapPost("/refresh", async (
            RefreshTokenCommand command,
            ISender mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(command, ct);
            return Results.Ok(result);
        })
        .WithName("RefreshToken");

        group.MapPost("/reset-password/initiate", async (
            InitiatePasswordResetCommand command,
            ISender mediator,
            CancellationToken ct) =>
        {
            await mediator.Send(command, ct);
            return Results.Accepted(); // Always 202 — anti-enumeration
        })
        .RequireRateLimiting("auth-password-reset")
        .WithName("InitiatePasswordReset");

        group.MapPost("/reset-password/complete", async (
            CompletePasswordResetCommand command,
            ISender mediator,
            CancellationToken ct) =>
        {
            await mediator.Send(command, ct);
            return Results.NoContent();
        })
        .WithName("CompletePasswordReset");

        return app;
    }

    private sealed record LoginRequest(
        string Email,
        string Password,
        string? DeviceFingerprint);
}
