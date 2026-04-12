using IamService.Domain.Aggregates.Session.DomainEvents;
using IamService.Domain.Aggregates.User;
using IamService.Domain.Common;

namespace IamService.Domain.Aggregates.Session;

public sealed class Session : AggregateRoot<SessionId>
{
    private static readonly TimeSpan DefaultSessionDuration = TimeSpan.FromMinutes(30);

    public UserId UserId { get; private set; } = null!;
    public string? DeviceId { get; private set; }
    public string IpAddress { get; private set; } = null!;
    public string? UserAgent { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public bool IsRevoked => RevokedAt.HasValue;
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => !IsRevoked && !IsExpired;

    private Session() { }

    public static Session Create(
        UserId userId,
        string ipAddress,
        string? userAgent = null,
        string? deviceId = null,
        TimeSpan? duration = null)
    {
        var now = DateTime.UtcNow;
        var sessionId = SessionId.New();

        var session = new Session
        {
            Id = sessionId,
            UserId = userId,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            DeviceId = deviceId,
            CreatedAt = now,
            ExpiresAt = now.Add(duration ?? DefaultSessionDuration),
            Version = 0
        };

        session.RaiseDomainEvent(new SessionCreatedDomainEvent(
            Guid.NewGuid(), now, sessionId, userId, ipAddress));

        return session;
    }

    public Result Revoke()
    {
        if (IsRevoked)
            return Result.Failure("Session is already revoked.");

        RevokedAt = DateTime.UtcNow;

        RaiseDomainEvent(new SessionRevokedDomainEvent(
            Guid.NewGuid(), RevokedAt.Value, Id, UserId));

        return Result.Success();
    }
}
