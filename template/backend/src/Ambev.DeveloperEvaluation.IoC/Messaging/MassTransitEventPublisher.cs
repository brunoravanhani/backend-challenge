using Ambev.DeveloperEvaluation.Common.Messaging;
using MassTransit;

namespace Ambev.DeveloperEvaluation.IoC.Messaging;

/// <summary>
/// MassTransit-based implementation of IEventPublisher that publishes events to the configured message broker.
/// </summary>
public class MassTransitEventPublisher : IEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitEventPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        return _publishEndpoint.Publish(message, cancellationToken);
    }
}
