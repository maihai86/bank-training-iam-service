using IamService.Application.Common.Interfaces;
using IamService.Domain.ValueObjects;
using MediatR;

namespace IamService.Application.Features.PasswordReset.Commands;

public sealed record InitiatePasswordResetCommand(string Email) : IRequest;

public sealed class InitiatePasswordResetCommandHandler : IRequestHandler<InitiatePasswordResetCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IEventPublisher _eventPublisher;

    public InitiatePasswordResetCommandHandler(
        IUserRepository userRepository,
        IEventPublisher eventPublisher)
    {
        _userRepository = userRepository;
        _eventPublisher = eventPublisher;
    }

    public async Task Handle(InitiatePasswordResetCommand request, CancellationToken cancellationToken)
    {
        // Anti-enumeration: always return 202 regardless of whether email exists
        var emailResult = Email.Create(request.Email);
        if (emailResult.IsFailure) return;

        var user = await _userRepository.FindByEmailAsync(emailResult.Value, cancellationToken);

        if (user is null) return; // Silently ignore — anti-enumeration

        // In a real implementation, generate reset token and publish event for email delivery
        // For now: no-op to demonstrate the anti-enumeration pattern
        await Task.CompletedTask;
    }
}
