using FluentAssertions;
using IamService.Domain.Aggregates.User;
using IamService.Domain.Aggregates.User.DomainEvents;
using IamService.Domain.ValueObjects;

namespace IamService.UnitTests.Aggregates;

public sealed class UserTests
{
    private static Email ValidEmail() => Email.Create("test@example.com").Value;
    private static PhoneNumber ValidPhone() => PhoneNumber.Create("+84901234567").Value;
    private const string ValidPassword = "P@ssword1234!";

    [Fact]
    public void Register_WithValidData_CreatesUserWithPendingVerificationStatus()
    {
        var result = User.Register(ValidEmail(), ValidPhone(), ValidPassword);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(UserStatus.PendingVerification);
        result.Value.KycStatus.Should().Be(KycVerificationStatus.NotStarted);
    }

    [Fact]
    public void Register_WithValidData_RaisesUserRegisteredDomainEvent()
    {
        var result = User.Register(ValidEmail(), ValidPhone(), ValidPassword);

        result.Value.DomainEvents.Should().ContainSingle();
        result.Value.DomainEvents[0].Should().BeOfType<UserRegisteredDomainEvent>();
    }

    [Fact]
    public void Register_WithEmptyPassword_ReturnsFailure()
    {
        var result = User.Register(ValidEmail(), ValidPhone(), "");

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void EnrollMfa_ForActiveUser_Succeeds()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;
        user.UpdateKycStatus(KycVerificationStatus.Approved); // Activate user
        user.ClearDomainEvents();

        var result = user.EnrollMfa(MfaType.Totp, "SECRETBASE32");

        result.IsSuccess.Should().BeTrue();
        user.IsMfaEnabled.Should().BeTrue();
        user.DomainEvents.Should().ContainSingle(e => e is MfaEnrolledDomainEvent);
    }

    [Fact]
    public void EnrollMfa_ForSuspendedUser_ReturnsFailure()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;
        user.Suspend("Test reason");
        user.ClearDomainEvents();

        var result = user.EnrollMfa(MfaType.Totp, "SECRETBASE32");

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void EnrollMfa_DuplicateMfaType_ReturnsFailure()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;
        user.EnrollMfa(MfaType.Totp, "SECRETBASE32");

        var result = user.EnrollMfa(MfaType.Totp, "ANOTHER_SECRET");

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void UpdateKycStatus_Approved_ChangesUserStatusToActive()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;

        user.UpdateKycStatus(KycVerificationStatus.Approved);

        user.KycStatus.Should().Be(KycVerificationStatus.Approved);
        user.Status.Should().Be(UserStatus.Active);
    }

    [Fact]
    public void UpdateKycStatus_Rejected_KeepsUserStatusAsPendingVerification()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;

        user.UpdateKycStatus(KycVerificationStatus.Rejected);

        user.KycStatus.Should().Be(KycVerificationStatus.Rejected);
        user.Status.Should().Be(UserStatus.PendingVerification);
    }

    [Fact]
    public void UpdateKycStatus_RaisesKycStatusUpdatedDomainEvent()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;
        user.ClearDomainEvents();

        user.UpdateKycStatus(KycVerificationStatus.Approved);

        user.DomainEvents.Should().ContainSingle(e => e is KycStatusUpdatedDomainEvent);
    }

    [Fact]
    public void LinkKeycloakIdentity_WithValidId_Succeeds()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;

        var result = user.LinkKeycloakIdentity("keycloak-user-123");

        result.IsSuccess.Should().BeTrue();
        user.KeycloakUserId.Should().Be("keycloak-user-123");
    }

    [Fact]
    public void LinkKeycloakIdentity_WithEmptyId_ReturnsFailure()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;

        var result = user.LinkKeycloakIdentity("");

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Suspend_ActiveUser_ChangesStatusToSuspended()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;
        user.ClearDomainEvents();

        var result = user.Suspend("Suspicious activity");

        result.IsSuccess.Should().BeTrue();
        user.Status.Should().Be(UserStatus.Suspended);
        user.DomainEvents.Should().ContainSingle(e => e is UserSuspendedDomainEvent);
    }

    [Fact]
    public void Suspend_AlreadySuspendedUser_ReturnsFailure()
    {
        var user = User.Register(ValidEmail(), ValidPhone(), ValidPassword).Value;
        user.Suspend("First reason");

        var result = user.Suspend("Second reason");

        result.IsFailure.Should().BeTrue();
    }
}
