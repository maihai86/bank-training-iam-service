using FluentAssertions;
using IamService.Domain.Aggregates.Consent;
using IamService.Domain.Aggregates.Consent.DomainEvents;
using IamService.Domain.Aggregates.User;

namespace IamService.UnitTests.Aggregates;

public sealed class ConsentTests
{
    [Fact]
    public void Grant_WithValidData_CreatesActiveConsent()
    {
        var userId = UserId.New();
        var scopes = new[] { ConsentScope.AccountsRead, ConsentScope.ProfileRead };

        var result = Consent.Grant(userId, "client-app", scopes);

        result.IsSuccess.Should().BeTrue();
        result.Value.IsActive.Should().BeTrue();
        result.Value.Scopes.Should().BeEquivalentTo(scopes);
    }

    [Fact]
    public void Grant_WithEmptyClientId_ReturnsFailure()
    {
        var result = Consent.Grant(UserId.New(), "", new[] { ConsentScope.AccountsRead });

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Grant_WithNoScopes_ReturnsFailure()
    {
        var result = Consent.Grant(UserId.New(), "client-app", Array.Empty<string>());

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Grant_WithInvalidScopes_ReturnsFailure()
    {
        var result = Consent.Grant(UserId.New(), "client-app", new[] { "invalid:scope" });

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Grant_RaisesConsentGrantedDomainEvent()
    {
        var result = Consent.Grant(UserId.New(), "client-app", new[] { ConsentScope.AccountsRead });

        result.Value.DomainEvents.Should().ContainSingle(e => e is ConsentGrantedDomainEvent);
    }

    [Fact]
    public void Revoke_ActiveConsent_DeactivatesIt()
    {
        var consent = Consent.Grant(UserId.New(), "client-app", new[] { ConsentScope.AccountsRead }).Value;
        consent.ClearDomainEvents();

        var result = consent.Revoke();

        result.IsSuccess.Should().BeTrue();
        consent.IsActive.Should().BeFalse();
        consent.DomainEvents.Should().ContainSingle(e => e is ConsentRevokedDomainEvent);
    }

    [Fact]
    public void Revoke_AlreadyRevokedConsent_ReturnsFailure()
    {
        var consent = Consent.Grant(UserId.New(), "client-app", new[] { ConsentScope.AccountsRead }).Value;
        consent.Revoke();

        var result = consent.Revoke();

        result.IsFailure.Should().BeTrue();
    }
}
