using IamService.Application.Features.Authentication.Commands;
using IamService.Application.Features.Authentication.Queries;
using MediatR;

namespace IamService.Api.Endpoints;

public static class SessionEndpoints
{
    public static IEndpointRouteBuilder MapSessionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/sessions").WithTags("Sessions").RequireAuthorization();

        group.MapGet("/{sessionId:guid}", async (
            Guid sessionId,
            ISender mediator,
            CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetSessionQuery(sessionId), ct);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithName("GetSession");

        group.MapDelete("/{sessionId:guid}", async (
            Guid sessionId,
            ISender mediator,
            CancellationToken ct) =>
        {
            await mediator.Send(new LogoutCommand(sessionId, null), ct);
            return Results.NoContent();
        })
        .WithName("RevokeSession");

        return app;
    }
}
