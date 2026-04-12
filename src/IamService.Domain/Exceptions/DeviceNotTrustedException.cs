namespace IamService.Domain.Exceptions;

public sealed class DeviceNotTrustedException : DomainException
{
    public DeviceNotTrustedException(string deviceFingerprint)
        : base($"Device '{deviceFingerprint}' is not trusted.") { }
}
