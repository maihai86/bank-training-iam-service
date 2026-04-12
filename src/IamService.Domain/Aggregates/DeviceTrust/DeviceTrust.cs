using IamService.Domain.Aggregates.DeviceTrust.DomainEvents;
using IamService.Domain.Aggregates.User;
using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.DeviceTrust;

public sealed class DeviceTrust : AggregateRoot<DeviceId>
{
    public UserId UserId { get; private set; } = null!;
    public string DeviceName { get; private set; } = null!;
    public string DeviceFingerprint { get; private set; } = null!;
    public DateTime TrustedAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public bool IsTrusted => !RevokedAt.HasValue;

    private DeviceTrust() { }

    public static DeviceTrust Trust(UserId userId, string deviceName, string deviceFingerprint)
    {
        if (string.IsNullOrWhiteSpace(deviceName))
            throw new ArgumentException("Device name cannot be empty.", nameof(deviceName));

        if (string.IsNullOrWhiteSpace(deviceFingerprint))
            throw new ArgumentException("Device fingerprint cannot be empty.", nameof(deviceFingerprint));

        var now = DateTime.UtcNow;
        var deviceId = DeviceId.New();

        var device = new DeviceTrust
        {
            Id = deviceId,
            UserId = userId,
            DeviceName = deviceName,
            DeviceFingerprint = deviceFingerprint,
            TrustedAt = now,
            Version = 0
        };

        device.RaiseDomainEvent(new DeviceTrustedDomainEvent(
            Guid.NewGuid(), now, deviceId, userId, deviceName));

        return device;
    }

    public Result Revoke()
    {
        if (!IsTrusted)
            return Result.Failure("Device trust is already revoked.");

        RevokedAt = DateTime.UtcNow;
        return Result.Success();
    }
}
