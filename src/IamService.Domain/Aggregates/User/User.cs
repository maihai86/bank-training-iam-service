using IamService.Domain.Aggregates.User.DomainEvents;
using IamService.Domain.Common;
using IamService.Domain.ValueObjects;

namespace IamService.Domain.Aggregates.User;

public sealed class User : AggregateRoot<UserId>
{
    private readonly List<MfaConfiguration> _mfaConfigurations = new();

    public Email Email { get; private set; } = null!;
    public PhoneNumber PhoneNumber { get; private set; } = null!;
    public HashedPassword Password { get; private set; } = null!;
    public UserStatus Status { get; private set; }
    public KycVerificationStatus KycStatus { get; private set; }
    public string? KeycloakUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public IReadOnlyList<MfaConfiguration> MfaConfigurations => _mfaConfigurations.AsReadOnly();

    public bool IsMfaEnabled => _mfaConfigurations.Any();

    private User() { }

    public static Result<User> Register(Email email, PhoneNumber phoneNumber, string plainPassword)
    {
        if (string.IsNullOrWhiteSpace(plainPassword))
            return Result<User>.Failure("Password cannot be empty.");

        var now = DateTime.UtcNow;
        var userId = UserId.New();

        var user = new User
        {
            Id = userId,
            Email = email,
            PhoneNumber = phoneNumber,
            Password = HashedPassword.FromPlainText(plainPassword),
            Status = UserStatus.PendingVerification,
            KycStatus = KycVerificationStatus.NotStarted,
            CreatedAt = now,
            UpdatedAt = now,
            Version = 0
        };

        user.RaiseDomainEvent(new UserRegisteredDomainEvent(
            Guid.NewGuid(),
            now,
            userId,
            email,
            phoneNumber));

        return Result<User>.Success(user);
    }

    public Result EnrollMfa(MfaType mfaType, string secretKey)
    {
        if (Status == UserStatus.Suspended)
            return Result.Failure("Cannot enroll MFA for a suspended user.");

        if (Status == UserStatus.Deactivated)
            return Result.Failure("Cannot enroll MFA for a deactivated user.");

        var existing = _mfaConfigurations.FirstOrDefault(m => m.MfaType == mfaType);
        if (existing is not null)
            return Result.Failure($"MFA type {mfaType} is already enrolled.");

        var mfaConfig = MfaConfiguration.Create(Id, mfaType, secretKey, isPrimary: !_mfaConfigurations.Any());
        _mfaConfigurations.Add(mfaConfig);
        UpdatedAt = DateTime.UtcNow;

        RaiseDomainEvent(new MfaEnrolledDomainEvent(Guid.NewGuid(), UpdatedAt, Id, mfaType));

        return Result.Success();
    }

    public Result UpdateKycStatus(KycVerificationStatus newStatus)
    {
        KycStatus = newStatus;
        UpdatedAt = DateTime.UtcNow;

        if (newStatus == KycVerificationStatus.Approved && Status == UserStatus.PendingVerification)
            Status = UserStatus.Active;

        RaiseDomainEvent(new KycStatusUpdatedDomainEvent(Guid.NewGuid(), UpdatedAt, Id, newStatus));

        return Result.Success();
    }

    public Result LinkKeycloakIdentity(string keycloakUserId)
    {
        if (string.IsNullOrWhiteSpace(keycloakUserId))
            return Result.Failure("Keycloak user ID cannot be empty.");

        KeycloakUserId = keycloakUserId;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success();
    }

    public Result Suspend(string reason)
    {
        if (Status == UserStatus.Suspended)
            return Result.Failure("User is already suspended.");

        Status = UserStatus.Suspended;
        UpdatedAt = DateTime.UtcNow;

        RaiseDomainEvent(new UserSuspendedDomainEvent(Guid.NewGuid(), UpdatedAt, Id, reason));

        return Result.Success();
    }

    public MfaConfiguration? GetPrimaryMfa() =>
        _mfaConfigurations.FirstOrDefault(m => m.IsPrimary);
}
