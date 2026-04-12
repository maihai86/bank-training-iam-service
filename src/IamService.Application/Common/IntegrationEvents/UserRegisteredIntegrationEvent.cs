namespace IamService.Application.Common.IntegrationEvents;

public sealed record UserRegisteredIntegrationEvent(
    Guid UserId,
    string Email,
    string PhoneNumber,
    DateTime RegisteredAt);
