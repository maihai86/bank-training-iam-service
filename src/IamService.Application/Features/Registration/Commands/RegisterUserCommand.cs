using MediatR;

namespace IamService.Application.Features.Registration.Commands;

public sealed record RegisterUserCommand(
    string Email,
    string PhoneNumber,
    string Password) : IRequest<RegisterUserResponse>;

public sealed record RegisterUserResponse(
    Guid UserId,
    string AccessToken,
    string RefreshToken,
    int ExpiresIn);
