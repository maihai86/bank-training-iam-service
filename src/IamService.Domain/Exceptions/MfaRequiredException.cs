namespace IamService.Domain.Exceptions;

public sealed class MfaRequiredException : DomainException
{
    public string MfaToken { get; }

    public MfaRequiredException(string mfaToken)
        : base("Multi-factor authentication is required.")
    {
        MfaToken = mfaToken;
    }
}
