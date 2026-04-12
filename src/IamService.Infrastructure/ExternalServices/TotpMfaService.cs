using IamService.Application.Common.Interfaces;
using IamService.Application.Common.Models;
using OtpNet;
// Otp.NET package namespace is OtpNet

namespace IamService.Infrastructure.ExternalServices;

public sealed class TotpMfaService : IMfaService
{
    private const int SecretSizeBytes = 20;
    private const int TotpWindowSeconds = 30;

    public Task<MfaChallenge> GenerateSecretAsync(
        string userId, string email, CancellationToken cancellationToken = default)
    {
        var secretBytes = KeyGeneration.GenerateRandomKey(SecretSizeBytes);
        var secretBase32 = Base32Encoding.ToString(secretBytes);

        var issuer = "IAM-Banking";
        var qrCodeUri = $"otpauth://totp/{Uri.EscapeDataString(issuer)}:{Uri.EscapeDataString(email)}" +
                        $"?secret={secretBase32}&issuer={Uri.EscapeDataString(issuer)}&algorithm=SHA1&digits=6&period={TotpWindowSeconds}";

        // MfaToken is a placeholder — in full implementation this would be a short-lived JWT
        var mfaToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

        return Task.FromResult(new MfaChallenge(secretBase32, qrCodeUri, mfaToken));
    }

    public Task<bool> ValidateCodeAsync(
        string secretKey, string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(code) || code.Length != 6)
            return Task.FromResult(false);

        var secretBytes = Base32Encoding.ToBytes(secretKey);
        var totp = new Totp(secretBytes);

        var isValid = totp.VerifyTotp(code, out _, VerificationWindow.RfcSpecifiedNetworkDelay);
        return Task.FromResult(isValid);
    }
}
