using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Consent;
using IamService.Domain.Aggregates.User;
using MediatR;

namespace IamService.Application.Features.Consent.Commands;

public sealed record GrantConsentCommand(
    Guid UserId,
    string ClientId,
    IReadOnlyList<string> Scopes,
    int? DurationDays = null) : IRequest<Guid>;

public sealed class GrantConsentCommandHandler : IRequestHandler<GrantConsentCommand, Guid>
{
    private readonly IConsentRepository _consentRepository;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _unitOfWork;

    public GrantConsentCommandHandler(
        IConsentRepository consentRepository,
        IEventPublisher eventPublisher,
        IUnitOfWork unitOfWork)
    {
        _consentRepository = consentRepository;
        _eventPublisher = eventPublisher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(GrantConsentCommand request, CancellationToken cancellationToken)
    {
        var duration = request.DurationDays.HasValue
            ? TimeSpan.FromDays(request.DurationDays.Value)
            : (TimeSpan?)null;

        var consentResult = Domain.Aggregates.Consent.Consent.Grant(
            UserId.From(request.UserId),
            request.ClientId,
            request.Scopes,
            duration);

        if (consentResult.IsFailure)
            throw new ArgumentException(consentResult.Error);

        var consent = consentResult.Value;
        await _consentRepository.AddAsync(consent, cancellationToken);

        foreach (var domainEvent in consent.DomainEvents)
            await _eventPublisher.PublishAsync(domainEvent, cancellationToken);

        consent.ClearDomainEvents();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return consent.Id.Value;
    }
}
