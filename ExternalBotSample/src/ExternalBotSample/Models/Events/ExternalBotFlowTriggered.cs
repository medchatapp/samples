using System.Text.Json.Serialization;

namespace ExternalBotSample.Models.Events;

/// <summary>
/// Webhook event triggered when an external bot flow step is reached.
/// This allows external systems to handle custom bot logic.
/// </summary>
[method: JsonConstructor]
public class ExternalBotFlowTriggered(Guid orgId, Guid chatId, Guid chatBotId, Guid executionId, string chatBotName, string externalBotFlowStepIdentifier, DateTime timestamp) 
    : MedchatWebhookEvent(timestamp, orgId)
{
    /// <summary>
    /// The type discriminator for this webhook event.
    /// </summary>
    public override string Type => nameof(ExternalBotFlowTriggered);

    /// <summary>
    /// The chat conversation ID where the external bot flow was triggered.
    /// </summary>
    public Guid ChatId { get; } = chatId;

    /// <summary>
    /// The ID of the chatbot that triggered the external flow.
    /// </summary>
    public Guid ChatBotId { get; } = chatBotId;

    /// <summary>
    /// The execution ID for this specific bot flow run.
    /// </summary>
    public Guid ExecutionId { get; } = executionId;

    /// <summary>
    /// The name of the chatbot that triggered the external flow.
    /// </summary>
    public string ChatBotName { get; } = chatBotName;

    /// <summary>
    /// The identifier of the external bot flow step that was triggered.
    /// This is used to determine which external logic to execute.
    /// </summary>
    public string ExternalBotFlowStepIdentifier { get; } = externalBotFlowStepIdentifier;
}