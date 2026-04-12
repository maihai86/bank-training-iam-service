using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.User;
using MediatR;
using DomainDeviceTrust = IamService.Domain.Aggregates.DeviceTrust.DeviceTrust;

namespace IamService.Application.Features.DeviceTrust.Commands;

public sealed record TrustDeviceCommand(
    Guid UserId,
    string DeviceName,
    string DeviceFingerprint) : IRequest<Guid>;

public sealed class TrustDeviceCommandHandler : IRequestHandler<TrustDeviceCommand, Guid>
{
    private readonly IDeviceTrustRepository _deviceTrustRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _unitOfWork;

    public TrustDeviceCommandHandler(
        IDeviceTrustRepository deviceTrustRepository,
        IEventPublisher eventPublisher,
        IUnitOfWork unitOfWork)
    {
        _deviceTrustRepository = deviceTrustRepository;
        _eventPublisher = eventPublisher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(TrustDeviceCommand request, CancellationToken cancellationToken)
    {
        var existing = await _deviceTrustRepository.FindByFingerprintAsync(
            UserId.From(request.UserId), request.DeviceFingerprint, cancellationToken);

        if (existing is not null && existing.IsTrusted)
            return existing.Id.Value;

        var device = DomainDeviceTrust.Trust(
            UserId.From(request.UserId),
            request.DeviceName,
            request.DeviceFingerprint);

        await _deviceTrustRepository.AddAsync(device, cancellationToken);

        foreach (var domainEvent in device.DomainEvents)
            await _eventPublisher.PublishAsync(domainEvent, cancellationToken);

        device.ClearDomainEvents();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return device.Id.Value;
    }
}
