using IamService.Application.Common.Interfaces;
using IamService.Application.Common.Models;
using MediatR;

namespace IamService.Application.Features.Authentication.Commands;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<TokenResponse>;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, TokenResponse>
{
    private readonly ITokenService _tokenService;

    public RefreshTokenCommandHandler(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public async Task<TokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        return await _tokenService.RefreshTokenAsync(request.RefreshToken, cancellationToken);
    }
}
