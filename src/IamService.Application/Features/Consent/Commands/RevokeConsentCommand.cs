using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Consent;
using MediatR;

namespace IamService.Application.Features.Consent.Commands;

public sealed record RevokeConsentCommand(Guid ConsentId) : IRequest;

public sealed class RevokeConsentCommandHandler : IRequestHandler<RevokeConsentCommand>
{
    private readonly IConsentRepository _consentRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _unitOfWork;

    public RevokeConsentCommandHandler(
        IConsentRepository consentRepository,
        IEventPublisher eventPublisher,
        IUnitOfWork unitOfWork)
    {
        _consentRepository = consentRepository;
        _eventPublisher = eventPublisher;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RevokeConsentCommand request, CancellationToken cancellationToken)
    {
        var consent = await _consentRepository.FindByIdAsync(
            ConsentId.From(request.ConsentId), cancellationToken);

        if (consent is null || !consent.IsActive) return;

        var result = consent.Revoke();
        if (result.IsFailure)
            throw new InvalidOperationException(result.Error);

        foreach (var domainEvent in consent.DomainEvents)
            await _eventPublisher.PublishAsync(domainEvent, cancellationToken);

        consent.ClearDomainEvents();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
