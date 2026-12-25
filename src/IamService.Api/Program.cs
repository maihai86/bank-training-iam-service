using IamService.Infrastructure.Persistence.EfCore;
using Microsoft.EntityFrameworkCore;
using IamService.Api.Endpoints;
using IamService.Api.Extensions;
using IamService.Api.Middleware;
using IamService.Application;
using IamService.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Application layer
builder.Services.AddApplication();

// Infrastructure layer
builder.Services.AddInfrastructure(builder.Configuration);

// API layer
builder.Services.AddApiServices(builder.Configuration);

// JWT Bearer Authentication via Keycloak
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Keycloak:Authority"];
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = false,   // Keycloak omits aud on client_credentials tokens; azp claim is used instead
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAudiences = [builder.Configuration["Keycloak:ClientId"]!],
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = ctx =>
            {
                // Accept tokens where azp matches our client (covers Keycloak client_credentials flow)
                var azp = ctx.Principal?.FindFirst("azp")?.Value;
                var clientId = builder.Configuration["Keycloak:ClientId"];
                if (azp != clientId)
                    ctx.Fail("Invalid azp claim.");
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Job migration lúc deploy: chạy migration rồi thoát, không mở cổng, không nối Kafka.
if (args.Contains("--migrate"))
{
    await using var scope = app.Services.CreateAsyncScope();
    await scope.ServiceProvider.GetRequiredService<IamDbContext>().Database.MigrateAsync();
    return;
}

// Middleware pipeline
app.UseCors("FrontendPolicy");
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "IAM Service v1"));
}

// Endpoints
app.MapAuthEndpoints();
app.MapMfaEndpoints();
app.MapDeviceEndpoints();
app.MapSessionEndpoints();
app.MapConsentEndpoints();

// Health checks
app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = _ => false // Liveness: always 200 if app is running
});

app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.Run();

// Make Program accessible for integration tests
public partial class Program { }
