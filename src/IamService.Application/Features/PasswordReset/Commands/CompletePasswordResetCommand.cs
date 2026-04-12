using MediatR;

namespace IamService.Application.Features.PasswordReset.Commands;

public sealed record CompletePasswordResetCommand(
    string ResetToken,
    string NewPassword) : IRequest;

public sealed class CompletePasswordResetCommandHandler : IRequestHandler<CompletePasswordResetCommand>
{
    public async Task Handle(CompletePasswordResetCommand request, CancellationToken cancellationToken)
    {
        // Token validation and password update would be implemented here
        // This is a stub — full implementation requires a PasswordResetToken entity/store
        await Task.CompletedTask;
    }
}
