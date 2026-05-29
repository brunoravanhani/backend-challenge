using Ambev.DeveloperEvaluation.Common.Messaging;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.IoC.Messaging;

/// <summary>
/// Decorator for IEventPublisher that enforces a publish timeout and swallows broker
/// connectivity failures so the originating business operation is never rolled back
/// due to messaging issues.
/// </summary>
public class ResilientEventPublisher : IEventPublisher
{
    private readonly IEventPublisher _inner;
    private readonly ILogger<ResilientEventPublisher> _logger;
    private readonly TimeSpan _timeout;

    public ResilientEventPublisher(
        IEventPublisher inner,
        ILogger<ResilientEventPublisher> logger,
        TimeSpan timeout)
    {
        _inner = inner;
        _logger = logger;
        _timeout = timeout;
    }

    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(_timeout);

        try
        {
            await _inner.PublishAsync(message, cts.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(
                "Publishing event {EventType} timed out after {Timeout}ms. " +
                "The operation will continue but the event was not delivered.",
                typeof(T).Name, _timeout.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "Failed to publish event {EventType} to the message broker. " +
                "The operation will continue but the event was not delivered.",
                typeof(T).Name);
        }
    }
}
