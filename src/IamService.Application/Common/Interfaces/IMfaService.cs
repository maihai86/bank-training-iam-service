using IamService.Application.Common.Models;

namespace IamService.Application.Common.Interfaces;

public interface IMfaService
{
    Task<MfaChallenge> GenerateSecretAsync(string userId, string email, CancellationToken cancellationToken = default);
    Task<bool> ValidateCodeAsync(string secretKey, string code, CancellationToken cancellationToken = default);
}
