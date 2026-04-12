using IamService.Application.Common.Interfaces;
using IamService.Application.Common.Models;

namespace IamService.IntegrationTests.Stubs;

public sealed class StubTokenService : ITokenService
{
    public Task<TokenResponse> IssueProvisionalTokenAsync(
        string userId, string email, CancellationToken cancellationToken = default)
    {
        var token = new TokenResponse(
            $"stub-access-token-{userId}",
            $"stub-refresh-token-{userId}",
            300);
        return Task.FromResult(token);
    }

    public Task<TokenResponse> IssueUserTokenAsync(
        string email, string password, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new TokenResponse("stub-access-token", "stub-refresh-token", 300));
    }

    public Task<TokenResponse> ExchangeAuthCodeAsync(
        string code, string redirectUri, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new TokenResponse("stub-access-token", "stub-refresh-token", 300));
    }

    public Task<TokenResponse> RefreshTokenAsync(
        string refreshToken, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new TokenResponse("stub-new-access-token", "stub-new-refresh-token", 300));
    }

    public Task RevokeTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
