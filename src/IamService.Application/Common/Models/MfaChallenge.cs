namespace IamService.Application.Common.Models;

public sealed record MfaChallenge(
    string SecretKey,
    string QrCodeUri,
    string MfaToken);
