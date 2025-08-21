using ExternalBotSample.Models.Events;
using System.Collections.Concurrent;

namespace ExternalBotSample.Services;

/// <summary>
/// In-memory service that simulates a service bus for background processing.
/// In a real application, this would be replaced with Azure Service Bus, RabbitMQ, etc.
/// </summary>
public class MockServiceBus
{
    private readonly ConcurrentQueue<MedchatWebhookEvent> _queue = new();
    private readonly SemaphoreSlim _signal = new(0);

    /// <summary>
    /// Queues an event for background processing.
    /// This method returns immediately, simulating how a real service bus works.
    /// </summary>
    public void QueueEvent(MedchatWebhookEvent @event)
    {
        _queue.Enqueue(@event);
            
        // Signal that an item is available
        _signal.Release();
    }

    /// <summary>
    /// Dequeues the next event for background processing.
    /// This method waits for items to become available.
    /// </summary>
    public async Task<MedchatWebhookEvent?> DequeueEventAsync(CancellationToken cancellationToken)
    {
        // Wait for an action to be available
        await _signal.WaitAsync(cancellationToken);

        return _queue.TryDequeue(out var action) ? action : null;
    }
}
