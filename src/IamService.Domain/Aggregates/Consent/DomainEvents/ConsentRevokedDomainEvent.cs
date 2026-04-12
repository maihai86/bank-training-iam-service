using IamService.Domain.Aggregates.User;
using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.Consent.DomainEvents;

public sealed record ConsentRevokedDomainEvent(
    Guid EventId,
    DateTime OccurredOn,
    ConsentId ConsentId,
    UserId UserId) : IDomainEvent;
