using IamService.Domain.Aggregates.DeviceTrust;
using IamService.Domain.Aggregates.User;

namespace IamService.Application.Common.Interfaces;

public interface IDeviceTrustRepository
{
    Task AddAsync(DeviceTrust device, CancellationToken cancellationToken = default);
    Task<DeviceTrust?> FindByIdAsync(DeviceId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DeviceTrust>> FindByUserIdAsync(UserId userId, CancellationToken cancellationToken = default);
    Task<DeviceTrust?> FindByFingerprintAsync(UserId userId, string fingerprint, CancellationToken cancellationToken = default);
    Task UpdateAsync(DeviceTrust device, CancellationToken cancellationToken = default);
}
