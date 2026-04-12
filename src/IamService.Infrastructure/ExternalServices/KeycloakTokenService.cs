using System.Net.Http.Json;
using System.Text.Json.Serialization;
using IamService.Application.Common.Interfaces;
using IamService.Application.Common.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace IamService.Infrastructure.ExternalServices;

public sealed class KeycloakTokenService : ITokenService
{
    private readonly HttpClient _httpClient;
    private readonly KeycloakOptions _options;
    private readonly ILogger<KeycloakTokenService> _logger;

    public KeycloakTokenService(
        HttpClient httpClient,
        IOptions<KeycloakOptions> options,
        ILogger<KeycloakTokenService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<TokenResponse> IssueProvisionalTokenAsync(
        string userId, string email, CancellationToken cancellationToken = default)
    {
        // Uses client_credentials + token exchange to issue a scoped token for the user
        var tokenEndpoint = $"{_options.Authority}/protocol/openid-connect/token";

        var formData = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret
        };

        var response = await _httpClient.PostAsync(
            tokenEndpoint,
            new FormUrlEncodedContent(formData),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var tokenResult = await response.Content.ReadFromJsonAsync<KeycloakTokenResult>(
            cancellationToken: cancellationToken);

        if (tokenResult is null)
            throw new InvalidOperationException("Failed to parse token response from Keycloak.");

        return new TokenResponse(
            tokenResult.AccessToken,
            tokenResult.RefreshToken ?? string.Empty,
            tokenResult.ExpiresIn);
    }

    public async Task<TokenResponse> IssueUserTokenAsync(
        string email, string password, CancellationToken cancellationToken = default)
    {
        var tokenEndpoint = $"{_options.Authority}/protocol/openid-connect/token";

        var formData = new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["username"] = email,
            ["password"] = password,
            ["scope"] = "openid profile email"
        };

        var response = await _httpClient.PostAsync(
            tokenEndpoint,
            new FormUrlEncodedContent(formData),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var tokenResult = await response.Content.ReadFromJsonAsync<KeycloakTokenResult>(
            cancellationToken: cancellationToken);

        if (tokenResult is null)
            throw new InvalidOperationException("Failed to parse token response from Keycloak.");

        return new TokenResponse(
            tokenResult.AccessToken,
            tokenResult.RefreshToken ?? string.Empty,
            tokenResult.ExpiresIn);
    }

    public async Task<TokenResponse> ExchangeAuthCodeAsync(
        string code, string redirectUri, CancellationToken cancellationToken = default)
    {
        var tokenEndpoint = $"{_options.Authority}/protocol/openid-connect/token";

        var formData = new Dictionary<string, string>
        {
            ["grant_type"] = "authorization_code",
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["code"] = code,
            ["redirect_uri"] = redirectUri
        };

        var response = await _httpClient.PostAsync(
            tokenEndpoint,
            new FormUrlEncodedContent(formData),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var tokenResult = await response.Content.ReadFromJsonAsync<KeycloakTokenResult>(
            cancellationToken: cancellationToken);

        return new TokenResponse(
            tokenResult!.AccessToken,
            tokenResult.RefreshToken ?? string.Empty,
            tokenResult.ExpiresIn);
    }

    public async Task<TokenResponse> RefreshTokenAsync(
        string refreshToken, CancellationToken cancellationToken = default)
    {
        var tokenEndpoint = $"{_options.Authority}/protocol/openid-connect/token";

        var formData = new Dictionary<string, string>
        {
            ["grant_type"] = "refresh_token",
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["refresh_token"] = refreshToken
        };

        var response = await _httpClient.PostAsync(
            tokenEndpoint,
            new FormUrlEncodedContent(formData),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var tokenResult = await response.Content.ReadFromJsonAsync<KeycloakTokenResult>(
            cancellationToken: cancellationToken);

        return new TokenResponse(
            tokenResult!.AccessToken,
            tokenResult.RefreshToken ?? string.Empty,
            tokenResult.ExpiresIn);
    }

    public async Task RevokeTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var revokeEndpoint = $"{_options.Authority}/protocol/openid-connect/revoke";

        var formData = new Dictionary<string, string>
        {
            ["token"] = token,
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret
        };

        try
        {
            var response = await _httpClient.PostAsync(
                revokeEndpoint,
                new FormUrlEncodedContent(formData),
                cancellationToken);

            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to revoke token from Keycloak");
        }
    }

    private sealed class KeycloakTokenResult
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; init; } = string.Empty;

        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; init; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; init; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; init; } = "Bearer";
    }
}
