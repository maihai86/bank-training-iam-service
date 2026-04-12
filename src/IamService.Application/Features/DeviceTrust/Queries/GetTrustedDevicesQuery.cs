using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.User;
using MediatR;

namespace IamService.Application.Features.DeviceTrust.Queries;

public sealed record GetTrustedDevicesQuery(Guid UserId) : IRequest<IReadOnlyList<DeviceTrustDto>>;

public sealed record DeviceTrustDto(
    Guid DeviceId,
    string DeviceName,
    string DeviceFingerprint,
    DateTime TrustedAt);

public sealed class GetTrustedDevicesQueryHandler : IRequestHandler<GetTrustedDevicesQuery, IReadOnlyList<DeviceTrustDto>>
{
    private readonly IDeviceTrustRepository _deviceTrustRepository;

    public GetTrustedDevicesQueryHandler(IDeviceTrustRepository deviceTrustRepository)
    {
        _deviceTrustRepository = deviceTrustRepository;
    }

    public async Task<IReadOnlyList<DeviceTrustDto>> Handle(GetTrustedDevicesQuery request, CancellationToken cancellationToken)
    {
        var devices = await _deviceTrustRepository.FindByUserIdAsync(
            UserId.From(request.UserId), cancellationToken);

        return devices
            .Where(d => d.IsTrusted)
            .Select(d => new DeviceTrustDto(d.Id.Value, d.DeviceName, d.DeviceFingerprint, d.TrustedAt))
            .ToList();
    }
}
