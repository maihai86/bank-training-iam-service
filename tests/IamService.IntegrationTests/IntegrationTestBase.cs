using IamService.Application.Common.Interfaces;
using IamService.Infrastructure.Persistence.EfCore;
using IamService.IntegrationTests.Stubs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

namespace IamService.IntegrationTests;

public abstract class IntegrationTestBase : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithDatabase("iam_test")
        .WithUsername("iam_user")
        .WithPassword("testpassword")
        .Build();

    private readonly RedisContainer _redis = new RedisBuilder()
        .Build();

    protected WebApplicationFactory<Program> Factory { get; private set; } = null!;
    protected HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await _redis.StartAsync();

        Factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("IntegrationTest");
                // Outside Development the JWT handler requires an HTTPS authority; no test calls it.
                builder.UseSetting("Keycloak:Authority", "https://keycloak.test/realms/banking");

                builder.ConfigureServices(services =>
                {
                    // Replace DbContext with test database
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<IamDbContext>));
                    if (descriptor is not null)
                        services.Remove(descriptor);

                    services.AddDbContext<IamDbContext>(options =>
                        options.UseNpgsql(_postgres.GetConnectionString()));

                    // Replace token service with stub
                    var tokenDescriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(ITokenService));
                    if (tokenDescriptor is not null)
                        services.Remove(tokenDescriptor);

                    services.AddScoped<ITokenService, StubTokenService>();

                    // Last registration wins
                    services.AddScoped<IEventPublisher, StubEventPublisher>();

                    // Override Redis connection
                    services.Configure<Microsoft.Extensions.Caching.StackExchangeRedis.RedisCacheOptions>(
                        options => options.Configuration = _redis.GetConnectionString());
                });
            });

        Client = Factory.CreateClient();

        // Apply migrations
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IamDbContext>();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        Client.Dispose();
        await Factory.DisposeAsync();
        await _postgres.DisposeAsync();
        await _redis.DisposeAsync();
    }
}
