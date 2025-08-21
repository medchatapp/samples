namespace ExternalBotSample.Models.Events;

/// <summary>
/// Webhook event triggered when a chat's context is updated.
/// This allows external systems to respond to context updates.
/// </summary>
public class ChatContextUpdated(Guid orgId, Guid chatId, DateTime timestamp, List<ChatContextUpdate> updates) 
    : MedchatWebhookEvent(timestamp, orgId)
{
    /// <summary>
    /// The type discriminator for this webhook event.
    /// </summary>
    public override string Type => nameof(ChatContextUpdated);

    /// <summary>
    /// The chat ID where the context was updated.
    /// </summary>
    public Guid ChatId { get; } = chatId;

    public List<ChatContextUpdate> Updates { get; set; } = updates;
}