using IamService.Domain.Aggregates.User;
using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.Session.DomainEvents;

public sealed record SessionCreatedDomainEvent(
    Guid EventId,
    DateTime OccurredOn,
    SessionId SessionId,
    UserId UserId,
    string IpAddress) : IDomainEvent;
