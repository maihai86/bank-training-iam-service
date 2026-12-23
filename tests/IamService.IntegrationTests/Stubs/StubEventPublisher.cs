using IamService.Application.Common.Interfaces;
using IamService.Domain.Common;

namespace IamService.IntegrationTests.Stubs;

/// <summary>Endpoint tests run without a Kafka broker.</summary>
public sealed class StubEventPublisher : IEventPublisher
{
    public Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
