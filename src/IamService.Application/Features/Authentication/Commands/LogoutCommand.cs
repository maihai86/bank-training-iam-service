using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Session;
using MediatR;

namespace IamService.Application.Features.Authentication.Commands;

public sealed record LogoutCommand(
    Guid SessionId,
    string? RefreshToken) : IRequest;

public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly ISessionRepository _sessionRepository;
    private readonly ITokenService _tokenService;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutCommandHandler(
        ISessionRepository sessionRepository,
        ITokenService tokenService,
        IEventPublisher eventPublisher,
        IUnitOfWork unitOfWork)
    {
        _sessionRepository = sessionRepository;
        _tokenService = tokenService;
        _eventPublisher = eventPublisher;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var sessionId = SessionId.From(request.SessionId);
        var session = await _sessionRepository.FindByIdAsync(sessionId, cancellationToken);

        if (session is not null && session.IsActive)
        {
            session.Revoke();

            foreach (var domainEvent in session.DomainEvents)
                await _eventPublisher.PublishAsync(domainEvent, cancellationToken);

            session.ClearDomainEvents();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
            await _tokenService.RevokeTokenAsync(request.RefreshToken, cancellationToken);
    }
}
