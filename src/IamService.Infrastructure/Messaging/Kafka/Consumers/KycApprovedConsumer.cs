using IamService.Application.Common.IntegrationEvents;
using IamService.Application.Features.Registration.Commands;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;

namespace IamService.Infrastructure.Messaging.Kafka.Consumers;

public sealed class KycApprovedConsumer : IConsumer<KycApprovedIntegrationEvent>
{
    private readonly ISender _mediator;
    private readonly ILogger<KycApprovedConsumer> _logger;

    public KycApprovedConsumer(ISender mediator, ILogger<KycApprovedConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<KycApprovedIntegrationEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("Received KycApprovedIntegrationEvent for user {UserId}", message.UserId);

        await _mediator.Send(new UpdateUserKycStatusCommand(message.UserId, message.RiskLevel));
    }
}
