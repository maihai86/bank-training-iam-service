using IamService.Domain.Aggregates.User;
using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.Session.DomainEvents;

public sealed record SessionRevokedDomainEvent(
    Guid EventId,
    DateTime OccurredOn,
    SessionId SessionId,
    UserId UserId) : IDomainEvent;
