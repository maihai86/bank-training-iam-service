using IamService.Application.Common.IntegrationEvents;
using IamService.Application.Common.Interfaces;
using IamService.Domain.Aggregates.Session.DomainEvents;
using IamService.Domain.Aggregates.User.DomainEvents;
using IamService.Domain.Common;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace IamService.Infrastructure.Messaging.Kafka.Publishers;

public sealed class KafkaEventPublisher : IEventPublisher
{
    private readonly IBus _bus;
    private readonly ITopicProducer<UserRegisteredIntegrationEvent> _userRegisteredProducer;
    private readonly ILogger<KafkaEventPublisher> _logger;

    public KafkaEventPublisher(
        IBus bus,
        ITopicProducer<UserRegisteredIntegrationEvent> userRegisteredProducer,
        ILogger<KafkaEventPublisher> logger)
    {
        _bus = bus;
        _userRegisteredProducer = userRegisteredProducer;
        _logger = logger;
    }

    public async Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        switch (domainEvent)
        {
            case UserRegisteredDomainEvent e:
                await _userRegisteredProducer.Produce(new UserRegisteredIntegrationEvent(
                    e.UserId.Value,
                    e.Email.Value,
                    e.PhoneNumber.Value,
                    e.OccurredOn), cancellationToken);
                break;

            case SessionCreatedDomainEvent e:
                await _bus.Publish(new LoginSucceededIntegrationEvent(
                    e.UserId.Value,
                    null,
                    e.IpAddress,
                    e.OccurredOn), cancellationToken);
                break;

            default:
                _logger.LogDebug("No integration event mapping for domain event {EventType}", domainEvent.GetType().Name);
                break;
        }
    }
}
