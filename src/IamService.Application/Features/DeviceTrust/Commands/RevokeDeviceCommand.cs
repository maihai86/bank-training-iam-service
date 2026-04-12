using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.DeviceTrust;
using MediatR;

namespace IamService.Application.Features.DeviceTrust.Commands;

public sealed record RevokeDeviceCommand(Guid DeviceId) : IRequest;

public sealed class RevokeDeviceCommandHandler : IRequestHandler<RevokeDeviceCommand>
{
    private readonly IDeviceTrustRepository _deviceTrustRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RevokeDeviceCommandHandler(IDeviceTrustRepository deviceTrustRepository, IUnitOfWork unitOfWork)
    {
        _deviceTrustRepository = deviceTrustRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RevokeDeviceCommand request, CancellationToken cancellationToken)
    {
        var device = await _deviceTrustRepository.FindByIdAsync(
            DeviceId.From(request.DeviceId), cancellationToken);

        if (device is null || !device.IsTrusted) return;

        device.Revoke();
        await _deviceTrustRepository.UpdateAsync(device, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
