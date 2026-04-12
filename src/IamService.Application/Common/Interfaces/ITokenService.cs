using IamService.Application.Common.Models;

namespace IamService.Application.Common.Interfaces;

public interface ITokenService
{
    Task<TokenResponse> IssueProvisionalTokenAsync(string userId, string email, CancellationToken cancellationToken = default);
    Task<TokenResponse> IssueUserTokenAsync(string email, string password, CancellationToken cancellationToken = default);
    Task<TokenResponse> ExchangeAuthCodeAsync(string code, string redirectUri, CancellationToken cancellationToken = default);
    Task<TokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    Task RevokeTokenAsync(string token, CancellationToken cancellationToken = default);
}
