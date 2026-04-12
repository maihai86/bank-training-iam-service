using FluentAssertions;
using IamService.Domain.ValueObjects;

namespace IamService.UnitTests.ValueObjects;

public sealed class ValueObjectTests
{
    public sealed class EmailTests
    {
        [Theory]
        [InlineData("user@example.com")]
        [InlineData("USER@EXAMPLE.COM")]
        [InlineData("user+tag@sub.example.org")]
        public void Create_WithValidEmail_Succeeds(string email)
        {
            var result = Email.Create(email);

            result.IsSuccess.Should().BeTrue();
            result.Value.Value.Should().Be(email.ToLowerInvariant());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("not-an-email")]
        [InlineData("@no-local.com")]
        [InlineData("no-at-sign")]
        public void Create_WithInvalidEmail_ReturnsFailure(string? email)
        {
            var result = Email.Create(email);

            result.IsFailure.Should().BeTrue();
        }

        [Fact]
        public void Create_NormalizesToLowerCase()
        {
            var result = Email.Create("USER@EXAMPLE.COM");

            result.Value.Value.Should().Be("user@example.com");
        }
    }

    public sealed class PhoneNumberTests
    {
        [Theory]
        [InlineData("+84901234567")]
        [InlineData("+12025551234")]
        [InlineData("+447911123456")]
        public void Create_WithValidInternationalFormat_Succeeds(string phone)
        {
            var result = PhoneNumber.Create(phone);

            result.IsSuccess.Should().BeTrue();
            result.Value.Value.Should().Be(phone);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("0901234567")]  // Missing +
        [InlineData("+1")]          // Too short
        [InlineData("84901234567")] // Missing +
        public void Create_WithInvalidFormat_ReturnsFailure(string? phone)
        {
            var result = PhoneNumber.Create(phone);

            result.IsFailure.Should().BeTrue();
        }
    }

    public sealed class HashedPasswordTests
    {
        [Fact]
        public void FromPlainText_CreatesHashedPassword()
        {
            var hashed = HashedPassword.FromPlainText("P@ssword1234!");

            hashed.Hash.Should().NotBeNullOrEmpty();
            hashed.Hash.Should().StartWith("$2");  // BCrypt hash prefix
        }

        [Fact]
        public void Verify_WithCorrectPassword_ReturnsTrue()
        {
            const string password = "P@ssword1234!";
            var hashed = HashedPassword.FromPlainText(password);

            hashed.Verify(password).Should().BeTrue();
        }

        [Fact]
        public void Verify_WithWrongPassword_ReturnsFalse()
        {
            var hashed = HashedPassword.FromPlainText("P@ssword1234!");

            hashed.Verify("WrongPassword!").Should().BeFalse();
        }

        [Fact]
        public void ToString_ReturnsRedacted()
        {
            var hashed = HashedPassword.FromPlainText("P@ssword1234!");

            hashed.ToString().Should().Be("[REDACTED]");
        }

        [Fact]
        public void FromHash_RehydratesFromExistingHash()
        {
            const string password = "P@ssword1234!";
            var original = HashedPassword.FromPlainText(password);
            var rehydrated = HashedPassword.FromHash(original.Hash);

            rehydrated.Verify(password).Should().BeTrue();
        }
    }
}
