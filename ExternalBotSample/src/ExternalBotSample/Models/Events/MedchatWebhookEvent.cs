using System.Text.Json.Serialization;

namespace ExternalBotSample.Models.Events;

/// <summary>
/// Base class for all Medchat webhook events.
/// Uses the "type" property as a discriminator for polymorphic deserialization.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
[JsonDerivedType(typeof(ExternalBotFlowTriggered), typeDiscriminator: nameof(ExternalBotFlowTriggered))]
[JsonDerivedType(typeof(ChatContextUpdated), typeDiscriminator: nameof(ChatContextUpdated))]
public abstract class MedchatWebhookEvent(DateTime timestamp, Guid orgId)
{
    /// <summary>
    /// The type discriminator that identifies the specific webhook event type.
    /// This property is used by System.Text.Json for polymorphic deserialization.
    /// </summary>
    public abstract string Type { get; }

    /// <summary>
    /// Timestamp when the webhook event was generated.
    /// </summary>
    public DateTime Timestamp { get; } = timestamp;

    /// <summary>
    /// Organization ID associated with the webhook event.
    /// </summary>
    public Guid OrgId { get; } = orgId;
}
