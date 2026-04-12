using IamService.Application.Features.DeviceTrust.Commands;
using IamService.Application.Features.DeviceTrust.Queries;
using MediatR;
using System.Security.Claims;

namespace IamService.Api.Endpoints;

public static class DeviceEndpoints
{
    public static IEndpointRouteBuilder MapDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/devices").WithTags("DeviceTrust").RequireAuthorization();

        group.MapGet("/", async (
            ISender mediator,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var userId = GetUserId(user);
            var result = await mediator.Send(new GetTrustedDevicesQuery(userId), ct);
            return Results.Ok(result);
        })
        .WithName("GetTrustedDevices");

        group.MapPost("/trust", async (
            TrustDeviceRequest request,
            ISender mediator,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var userId = GetUserId(user);
            var command = new TrustDeviceCommand(userId, request.DeviceName ?? "Unknown Device", request.DeviceFingerprint);
            var deviceId = await mediator.Send(command, ct);
            return Results.Created($"/api/v1/devices/{deviceId}", new { deviceId });
        })
        .WithName("TrustDevice");

        group.MapDelete("/{deviceId:guid}", async (
            Guid deviceId,
            ISender mediator,
            CancellationToken ct) =>
        {
            await mediator.Send(new RevokeDeviceCommand(deviceId), ct);
            return Results.NoContent();
        })
        .WithName("RevokeDevice");

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in token.");
        return Guid.Parse(sub);
    }

    private sealed record TrustDeviceRequest(string DeviceFingerprint, string? DeviceName = null);
}
