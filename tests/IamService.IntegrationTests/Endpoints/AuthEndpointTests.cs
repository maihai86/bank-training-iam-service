using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace IamService.IntegrationTests.Endpoints;

[Trait("Category", "Integration")]
public sealed class AuthEndpointTests : IntegrationTestBase
{
    [Fact]
    public async Task Register_WithValidData_Returns201()
    {
        var request = new
        {
            email = "newuser@example.com",
            phoneNumber = "+84901234567",
            password = "P@ssword1234!"
        };

        var response = await Client.PostAsJsonAsync("/api/v1/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_Returns409()
    {
        var request = new
        {
            email = "duplicate@example.com",
            phoneNumber = "+84901234567",
            password = "P@ssword1234!"
        };

        await Client.PostAsJsonAsync("/api/v1/auth/register", request);
        var response = await Client.PostAsJsonAsync("/api/v1/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_WithInvalidPayload_Returns400()
    {
        var request = new
        {
            email = "not-an-email",
            phoneNumber = "invalid-phone",
            password = "short"
        };

        var response = await Client.PostAsJsonAsync("/api/v1/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PasswordReset_Initiate_AlwaysReturns202()
    {
        // Test with email that doesn't exist — should still return 202
        var request = new { email = "nonexistent@example.com" };

        var response = await Client.PostAsJsonAsync("/api/v1/auth/reset-password/initiate", request);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);
    }

    [Fact]
    public async Task PasswordReset_InitiateWithExistingEmail_AlsoReturns202()
    {
        // Register a user first
        var registerRequest = new
        {
            email = "resetuser@example.com",
            phoneNumber = "+84901234568",
            password = "P@ssword1234!"
        };
        await Client.PostAsJsonAsync("/api/v1/auth/register", registerRequest);

        // Then initiate password reset
        var request = new { email = "resetuser@example.com" };
        var response = await Client.PostAsJsonAsync("/api/v1/auth/reset-password/initiate", request);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);
    }
}
