using IamService.Domain.Aggregates.Consent.DomainEvents;
using IamService.Domain.Aggregates.User;
using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.Consent;

public sealed class Consent : AggregateRoot<ConsentId>
{
    private readonly List<string> _scopes = new();

    public UserId UserId { get; private set; } = null!;
    public string ClientId { get; private set; } = null!;
    public IReadOnlyList<string> Scopes => _scopes.AsReadOnly();
    public DateTime GrantedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public bool IsActive => !RevokedAt.HasValue && DateTime.UtcNow < ExpiresAt;

    private Consent() { }

    public static Result<Consent> Grant(
        UserId userId,
        string clientId,
        IEnumerable<string> scopes,
        TimeSpan? duration = null)
    {
        if (string.IsNullOrWhiteSpace(clientId))
            return Result<Consent>.Failure("Client ID cannot be empty.");

        var scopeList = scopes.ToList();
        if (!scopeList.Any())
            return Result<Consent>.Failure("At least one scope must be provided.");

        var invalidScopes = scopeList.Where(s => !ConsentScope.IsValid(s)).ToList();
        if (invalidScopes.Any())
            return Result<Consent>.Failure($"Invalid scopes: {string.Join(", ", invalidScopes)}");

        var now = DateTime.UtcNow;
        var consentId = ConsentId.New();

        var consent = new Consent
        {
            Id = consentId,
            UserId = userId,
            ClientId = clientId,
            GrantedAt = now,
            ExpiresAt = now.Add(duration ?? TimeSpan.FromDays(90)),
            Version = 0
        };
        consent._scopes.AddRange(scopeList);

        consent.RaiseDomainEvent(new ConsentGrantedDomainEvent(
            Guid.NewGuid(), now, consentId, userId, clientId, scopeList.AsReadOnly()));

        return Result<Consent>.Success(consent);
    }

    public Result Revoke()
    {
        if (!IsActive)
            return Result.Failure("Consent is already revoked or expired.");

        RevokedAt = DateTime.UtcNow;

        RaiseDomainEvent(new ConsentRevokedDomainEvent(
            Guid.NewGuid(), RevokedAt.Value, Id, UserId));

        return Result.Success();
    }
}
