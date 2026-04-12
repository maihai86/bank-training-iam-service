using IamService.Domain.Aggregates.User;
using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.Consent.DomainEvents;

public sealed record ConsentGrantedDomainEvent(
    Guid EventId,
    DateTime OccurredOn,
    ConsentId ConsentId,
    UserId UserId,
    string ClientId,
    IReadOnlyList<string> Scopes) : IDomainEvent;
