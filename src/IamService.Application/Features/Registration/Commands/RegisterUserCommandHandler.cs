using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.User;
using IamService.Domain.Exceptions;
using IamService.Domain.ValueObjects;
using MediatR;

namespace IamService.Application.Features.Registration.Commands;

public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IEventPublisher _eventPublisher;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        ITokenService tokenService,
        IEventPublisher eventPublisher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _eventPublisher = eventPublisher;
        _unitOfWork = unitOfWork;
    }

    public async Task<RegisterUserResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure)
            throw new ArgumentException(emailResult.Error);

        var phoneResult = PhoneNumber.Create(request.PhoneNumber);
        if (phoneResult.IsFailure)
            throw new ArgumentException(phoneResult.Error);

        var emailExists = await _userRepository.ExistsByEmailAsync(emailResult.Value, cancellationToken);
        if (emailExists)
            throw new UserAlreadyExistsException(request.Email);

        var userResult = User.Register(emailResult.Value, phoneResult.Value, request.Password);
        if (userResult.IsFailure)
            throw new ArgumentException(userResult.Error);

        var user = userResult.Value;

        await _userRepository.AddAsync(user, cancellationToken);

        // Publish domain events (outbox pattern)
        foreach (var domainEvent in user.DomainEvents)
            await _eventPublisher.PublishAsync(domainEvent, cancellationToken);

        user.ClearDomainEvents();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = await _tokenService.IssueProvisionalTokenAsync(
            user.Id.Value.ToString(),
            user.Email.Value,
            cancellationToken);

        return new RegisterUserResponse(
            user.Id.Value,
            token.AccessToken,
            token.RefreshToken,
            token.ExpiresIn);
    }
}
