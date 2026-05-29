namespace Ambev.DeveloperEvaluation.Common.Messaging;

/// <summary>
/// Abstraction for publishing domain events to a message broker.
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class;
}
