namespace IamService.Domain.Aggregates.Consent;

public static class ConsentScope
{
    public const string AccountsRead = "accounts:read";
    public const string PaymentsWrite = "payments:write";
    public const string PaymentsRead = "payments:read";
    public const string ProfileRead = "profile:read";
    public const string ProfileWrite = "profile:write";
    public const string CardsRead = "cards:read";
    public const string CardsWrite = "cards:write";

    public static readonly IReadOnlySet<string> AllScopes = new HashSet<string>
    {
        AccountsRead, PaymentsWrite, PaymentsRead, ProfileRead, ProfileWrite, CardsRead, CardsWrite
    };

    public static bool IsValid(string scope) => AllScopes.Contains(scope);
}
