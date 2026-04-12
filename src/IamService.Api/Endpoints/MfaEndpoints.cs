using IamService.Application.Features.Mfa.Commands;
using IamService.Application.Features.Mfa.Queries;
using MediatR;
using System.Security.Claims;

namespace IamService.Api.Endpoints;

public static class MfaEndpoints
{
    public static IEndpointRouteBuilder MapMfaEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/mfa").WithTags("MFA").RequireAuthorization();

        group.MapPost("/enroll", async (
            EnrollMfaRequest request,
            ISender mediator,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var userId = GetUserId(user);
            var command = new EnrollMfaCommand(userId, request.MfaType);
            var result = await mediator.Send(command, ct);
            return Results.Ok(result);
        })
        .WithName("EnrollMfa");

        group.MapPost("/verify", async (
            VerifyMfaRequest request,
            ISender mediator,
            ClaimsPrincipal user,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userId = GetUserId(user);
            var command = new VerifyMfaCommand(
                userId,
                request.Code,
                httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                httpContext.Request.Headers.UserAgent);

            var result = await mediator.Send(command, ct);
            return Results.Ok(result);
        })
        .WithName("VerifyMfa");

        group.MapGet("/status", async (
            ISender mediator,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var userId = GetUserId(user);
            var result = await mediator.Send(new GetMfaStatusQuery(userId), ct);
            return Results.Ok(result);
        })
        .WithName("GetMfaStatus");

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in token.");
        return Guid.Parse(sub);
    }

    private sealed record EnrollMfaRequest(IamService.Domain.Aggregates.User.MfaType MfaType);
    private sealed record VerifyMfaRequest(string Code);
}
