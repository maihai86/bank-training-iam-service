using IamService.Domain.Common;
using IamService.Domain.ValueObjects;

namespace IamService.Domain.Aggregates.User.DomainEvents;

public sealed record UserRegisteredDomainEvent(
    Guid EventId,
    DateTime OccurredOn,
    UserId UserId,
    Email Email,
    PhoneNumber PhoneNumber) : IDomainEvent;
