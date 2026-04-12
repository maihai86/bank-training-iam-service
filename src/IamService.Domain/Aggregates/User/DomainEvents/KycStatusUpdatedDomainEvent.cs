using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.User.DomainEvents;

public sealed record KycStatusUpdatedDomainEvent(
    Guid EventId,
    DateTime OccurredOn,
    UserId UserId,
    KycVerificationStatus NewStatus) : IDomainEvent;
