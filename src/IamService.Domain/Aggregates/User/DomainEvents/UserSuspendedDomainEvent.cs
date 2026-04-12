using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.User.DomainEvents;

public sealed record UserSuspendedDomainEvent(
    Guid EventId,
    DateTime OccurredOn,
    UserId UserId,
    string Reason) : IDomainEvent;
