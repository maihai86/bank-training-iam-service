using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.User;
using MediatR;

namespace IamService.Application.Features.Registration.Commands;

public sealed record UpdateUserKycStatusCommand(
    Guid UserId,
    string RiskLevel) : IRequest;

public sealed class UpdateUserKycStatusCommandHandler : IRequestHandler<UpdateUserKycStatusCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserKycStatusCommandHandler(
        IUserRepository userRepository,
        IEventPublisher eventPublisher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _eventPublisher = eventPublisher;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateUserKycStatusCommand request, CancellationToken cancellationToken)
    {
        var userId = UserId.From(request.UserId);
        var user = await _userRepository.FindByIdAsync(userId, cancellationToken);

        if (user is null) return; // Idempotent — already processed or user deleted

        var newStatus = request.RiskLevel.ToUpperInvariant() == "REJECTED"
            ? KycVerificationStatus.Rejected
            : KycVerificationStatus.Approved;

        user.UpdateKycStatus(newStatus);

        foreach (var domainEvent in user.DomainEvents)
            await _eventPublisher.PublishAsync(domainEvent, cancellationToken);

        user.ClearDomainEvents();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
