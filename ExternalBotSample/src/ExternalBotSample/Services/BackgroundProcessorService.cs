namespace ExternalBotSample.Services;

/// <summary>
/// Background service that processes queued actions from the background queue.
/// This simulates what would run as a separate worker process in a real service bus architecture.
/// </summary>
public class BackgroundProcessorService(MockServiceBus queueService, MedchatEventHandler eventHandler) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var @event = await queueService.DequeueEventAsync(cancellationToken);
                if (@event != null)
                    await eventHandler.HandleMedchatWebhookEventAsync(@event);
            }
            catch (OperationCanceledException)
            {
                // Expected when cancellation is requested
                break;
            }
            catch (Exception)
            {
                // In a real implementation, you might want to:
                // - Log the error
                // - Retry the action
                // - Send to a dead letter queue
                // - Implement exponential backoff
                await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            }
        }
    }
}
