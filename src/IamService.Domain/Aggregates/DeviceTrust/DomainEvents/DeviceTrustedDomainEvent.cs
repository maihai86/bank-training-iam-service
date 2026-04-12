using IamService.Domain.Aggregates.User;
using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.DeviceTrust.DomainEvents;

public sealed record DeviceTrustedDomainEvent(
    Guid EventId,
    DateTime OccurredOn,
    DeviceId DeviceId,
    UserId UserId,
    string DeviceName) : IDomainEvent;
