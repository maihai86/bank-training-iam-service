namespace IamService.Application.Common.IntegrationEvents;

public sealed record KycApprovedIntegrationEvent(
    Guid UserId,
    string RiskLevel,
    DateTime ApprovedAt);
