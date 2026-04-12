using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.User.DomainEvents;

public sealed record MfaEnrolledDomainEvent(
    Guid EventId,
    DateTime OccurredOn,
    UserId UserId,
    MfaType MfaType) : IDomainEvent;
