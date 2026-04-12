using IamService.Application.Features.Consent.Commands;
using IamService.Application.Features.Consent.Queries;
using MediatR;
using System.Security.Claims;

namespace IamService.Api.Endpoints;

public static class ConsentEndpoints
{
    public static IEndpointRouteBuilder MapConsentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/consents").WithTags("Consents").RequireAuthorization();

        group.MapGet("/", async (
            ISender mediator,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var userId = GetUserId(user);
            var result = await mediator.Send(new GetActiveConsentsQuery(userId), ct);
            return Results.Ok(result);
        })
        .WithName("GetActiveConsents");

        group.MapPost("/", async (
            GrantConsentCommand command,
            ISender mediator,
            CancellationToken ct) =>
        {
            var consentId = await mediator.Send(command, ct);
            return Results.Created($"/api/v1/consents/{consentId}", new { consentId });
        })
        .WithName("GrantConsent");

        group.MapDelete("/{consentId:guid}", async (
            Guid consentId,
            ISender mediator,
            CancellationToken ct) =>
        {
            await mediator.Send(new RevokeConsentCommand(consentId), ct);
            return Results.NoContent();
        })
        .WithName("RevokeConsent");

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User ID not found in token.");
        return Guid.Parse(sub);
    }
}
