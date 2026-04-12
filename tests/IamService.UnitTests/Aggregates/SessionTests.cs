using FluentAssertions;
using IamService.Domain.Aggregates.Session;
using IamService.Domain.Aggregates.Session.DomainEvents;
using IamService.Domain.Aggregates.User;

namespace IamService.UnitTests.Aggregates;

public sealed class SessionTests
{
    [Fact]
    public void Create_WithValidData_CreatesActiveSession()
    {
        var userId = UserId.New();

        var session = Session.Create(userId, "192.168.1.1", "Mozilla/5.0");

        session.UserId.Should().Be(userId);
        session.IpAddress.Should().Be("192.168.1.1");
        session.IsActive.Should().BeTrue();
        session.IsRevoked.Should().BeFalse();
    }

    [Fact]
    public void Create_RaisesSessionCreatedDomainEvent()
    {
        var session = Session.Create(UserId.New(), "127.0.0.1");

        session.DomainEvents.Should().ContainSingle(e => e is SessionCreatedDomainEvent);
    }

    [Fact]
    public void Revoke_ActiveSession_SetsRevokedAt()
    {
        var session = Session.Create(UserId.New(), "127.0.0.1");
        session.ClearDomainEvents();

        var result = session.Revoke();

        result.IsSuccess.Should().BeTrue();
        session.IsRevoked.Should().BeTrue();
        session.RevokedAt.Should().NotBeNull();
        session.DomainEvents.Should().ContainSingle(e => e is SessionRevokedDomainEvent);
    }

    [Fact]
    public void Revoke_AlreadyRevokedSession_ReturnsFailure()
    {
        var session = Session.Create(UserId.New(), "127.0.0.1");
        session.Revoke();

        var result = session.Revoke();

        result.IsFailure.Should().BeTrue();
    }
}
