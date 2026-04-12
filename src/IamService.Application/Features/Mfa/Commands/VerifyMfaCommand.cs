using IamService.Application.Common.Interfaces;
using IamService.Application.Common.Models;
using IamService.Domain.Aggregates.Session;
using IamService.Domain.Aggregates.User;
using IamService.Domain.Exceptions;
using MediatR;

namespace IamService.Application.Features.Mfa.Commands;

public sealed record VerifyMfaCommand(
    Guid UserId,
    string Code,
    string IpAddress,
    string? UserAgent) : IRequest<TokenResponse>;

public sealed class VerifyMfaCommandHandler : IRequestHandler<VerifyMfaCommand, TokenResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IMfaService _mfaService;
    private readonly ITokenService _tokenService;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _unitOfWork;

    public VerifyMfaCommandHandler(
        IUserRepository userRepository,
        ISessionRepository sessionRepository,
        IMfaService mfaService,
        ITokenService tokenService,
        IEventPublisher eventPublisher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _mfaService = mfaService;
        _tokenService = tokenService;
        _eventPublisher = eventPublisher;
        _unitOfWork = unitOfWork;
    }

    public async Task<TokenResponse> Handle(VerifyMfaCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.FindByIdAsync(UserId.From(request.UserId), cancellationToken)
            ?? throw new InvalidCredentialsException();

        var primaryMfa = user.GetPrimaryMfa()
            ?? throw new InvalidOperationException("No MFA configuration found.");

        var isValid = await _mfaService.ValidateCodeAsync(primaryMfa.SecretKey, request.Code, cancellationToken);
        if (!isValid)
            throw new InvalidCredentialsException();

        var session = Session.Create(user.Id, request.IpAddress, request.UserAgent);
        await _sessionRepository.AddAsync(session, cancellationToken);

        foreach (var domainEvent in session.DomainEvents)
            await _eventPublisher.PublishAsync(domainEvent, cancellationToken);

        session.ClearDomainEvents();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _tokenService.IssueProvisionalTokenAsync(
            user.Id.Value.ToString(),
            user.Email.Value,
            cancellationToken);
    }
}
