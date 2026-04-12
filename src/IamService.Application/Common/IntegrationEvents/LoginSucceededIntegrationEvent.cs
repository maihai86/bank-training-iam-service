namespace IamService.Application.Common.IntegrationEvents;

public sealed record LoginSucceededIntegrationEvent(
    Guid UserId,
    string? DeviceId,
    string IpAddress,
    DateTime OccurredAt);
