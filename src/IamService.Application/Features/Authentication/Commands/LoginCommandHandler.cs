using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Session;
using IamService.Domain.Aggregates.User;
using IamService.Domain.Exceptions;
using IamService.Domain.ValueObjects;
using MediatR;

namespace IamService.Application.Features.Authentication.Commands;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly ITokenService _tokenService;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _unitOfWork;

    public LoginCommandHandler(
        IUserRepository userRepository,
        ISessionRepository sessionRepository,
        ITokenService tokenService,
        IEventPublisher eventPublisher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
        _tokenService = tokenService;
        _eventPublisher = eventPublisher;
        _unitOfWork = unitOfWork;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
            throw new InvalidCredentialsException();

        var user = await _userRepository.FindByEmailAsync(emailResult.Value, cancellationToken);

        if (user is null || !user.Password.Verify(request.Password))
            throw new InvalidCredentialsException();

        if (user.Status == UserStatus.Suspended)
            throw new InvalidOperationException("Account is suspended.");

        if (user.IsMfaEnabled)
        {
            // Issue short-lived MFA token and require MFA verification
            var mfaToken = await _tokenService.IssueProvisionalTokenAsync(
                user.Id.Value.ToString(),
                user.Email.Value,
                cancellationToken);

            return new LoginResponse(
                RequiresMfa: true,
                MfaToken: mfaToken.AccessToken,
                AccessToken: null,
                RefreshToken: null,
                ExpiresIn: null,
                SessionId: null);
        }

        var session = Session.Create(
            user.Id,
            request.IpAddress,
            request.UserAgent,
            request.DeviceFingerprint);

        await _sessionRepository.AddAsync(session, cancellationToken);

        foreach (var domainEvent in session.DomainEvents)
            await _eventPublisher.PublishAsync(domainEvent, cancellationToken);

        session.ClearDomainEvents();
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = await _tokenService.IssueProvisionalTokenAsync(
            user.Id.Value.ToString(),
            user.Email.Value,
            cancellationToken);

        return new LoginResponse(
            RequiresMfa: false,
            MfaToken: null,
            AccessToken: token.AccessToken,
            RefreshToken: token.RefreshToken,
            ExpiresIn: token.ExpiresIn,
            SessionId: session.Id.Value);
    }
}
