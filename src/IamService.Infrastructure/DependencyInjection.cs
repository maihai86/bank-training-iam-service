using IamService.Application.Common.IntegrationEvents;
using IamService.Application.Common.Interfaces;
using IamService.Infrastructure.Caching;
using IamService.Infrastructure.ExternalServices;
using IamService.Infrastructure.Messaging.Kafka.Publishers;
using IamService.Infrastructure.Persistence.Dapper;
using IamService.Infrastructure.Persistence.EfCore;
using IamService.Infrastructure.Persistence.EfCore.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace IamService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // EF Core
        services.AddDbContext<IamDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default"),
                npgsql => npgsql.EnableRetryOnFailure(3)));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<IamDbContext>());

        // Repositories
        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddScoped<ISessionRepository, EfSessionRepository>();
        services.AddScoped<IDeviceTrustRepository, EfDeviceTrustRepository>();
        services.AddScoped<IConsentRepository, EfConsentRepository>();

        // Dapper read repositories
        var connectionString = configuration.GetConnectionString("Default") ?? string.Empty;
        services.AddSingleton(_ => new DapperSessionReadRepository(connectionString));
        services.AddSingleton(_ => new DapperDeviceTrustReadRepository(connectionString));

        // Keycloak
        services.Configure<KeycloakOptions>(configuration.GetSection(KeycloakOptions.SectionName));
        services.AddHttpClient<KeycloakTokenService>();
        services.AddScoped<ITokenService, KeycloakTokenService>();

        // MFA
        services.AddScoped<IMfaService, TotpMfaService>();

        // Redis + HybridCache
        services.AddStackExchangeRedisCache(options =>
            options.Configuration = configuration["Redis:ConnectionString"]);
        services.AddHybridCache();
        services.AddSingleton<HybridCacheSessionStore>();

        // MassTransit + Kafka
        services.AddMassTransit(x =>
        {
            x.AddConsumer<IamService.Infrastructure.Messaging.Kafka.Consumers.KycApprovedConsumer>();

            x.UsingInMemory((ctx, cfg) =>
            {
                // Primary transport for in-process messaging; integration events leave through the Kafka rider below
                cfg.ConfigureEndpoints(ctx);
            });

            x.AddRider(rider =>
            {
                rider.AddProducer<UserRegisteredIntegrationEvent>("iam.user-registered");

                rider.UsingKafka((_, kafka) =>
                    kafka.Host(configuration["Kafka:Bootstraps"]
                        ?? throw new InvalidOperationException("Kafka:Bootstraps is not configured.")));
            });
        });

        services.AddScoped<IEventPublisher, KafkaEventPublisher>();

        // OpenTelemetry
        services.AddOpenTelemetry()
            .WithTracing(tracing =>
            {
                tracing
                    .SetResourceBuilder(ResourceBuilder.CreateDefault().AddService("iam-service"))
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter(opts =>
                        opts.Endpoint = new Uri(configuration["OpenTelemetry:Endpoint"] ?? "http://localhost:4317"));
            });

        // Health checks
        services.AddHealthChecks()
            .AddNpgSql(connectionString, name: "postgres", tags: ["ready"])
            .AddRedis(configuration["Redis:ConnectionString"] ?? "localhost", name: "redis", tags: ["ready"])
            .AddUrlGroup(
                new Uri($"{configuration["Keycloak:Authority"]}/.well-known/openid-configuration"),
                name: "keycloak",
                tags: ["ready"]);

        return services;
    }
}
