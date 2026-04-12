using MediatR;

namespace IamService.Application.Features.Authentication.Commands;

public sealed record LoginCommand(
    string Email,
    string Password,
    string IpAddress,
    string? UserAgent,
    string? DeviceFingerprint) : IRequest<LoginResponse>;

public sealed record LoginResponse(
    bool RequiresMfa,
    string? MfaToken,
    string? AccessToken,
    string? RefreshToken,
    int? ExpiresIn,
    Guid? SessionId);
