using ExternalBotSample.Models.Events;
using ExternalBotSample.Models.Messages.Blocks;
using System.Text.Json;

namespace ExternalBotSample.Services;

public class MedchatEventHandler(MedchatClient medchatClient, ILogger<MedchatEventHandler> logger)
{
    private readonly Dictionary<Guid, Guid> _chatIdToExecutionIdMap = [];

    public Task HandleMedchatWebhookEventAsync(MedchatWebhookEvent @event)
    {
        logger.LogInformation("Handling {EventType} event...", @event.Type);
        return @event switch
        {
            ExternalBotFlowTriggered externalBotFlowTriggered => HandleExternalBotFlowTriggeredAsync(externalBotFlowTriggered),
            ChatContextUpdated chatContextUpdated => HandleChatContextUpdatedAsync(chatContextUpdated),
            _ => Task.CompletedTask
        };
    }

    private async Task HandleExternalBotFlowTriggeredAsync(ExternalBotFlowTriggered externalBotFlowTriggered)
    {
        _chatIdToExecutionIdMap[externalBotFlowTriggered.ChatId] = externalBotFlowTriggered.ExecutionId;

        await SendRandomMessageAsync(externalBotFlowTriggered.OrgId, externalBotFlowTriggered.ChatId);
    }

    private async Task HandleChatContextUpdatedAsync(ChatContextUpdated chatContextUpdated)
    {
        // Log the updated chat context
        var messageIds = chatContextUpdated.Updates
            .OfType<UserInputAdded>()
            .Select(x => x.MessageId)
            .Distinct();
        foreach (var messageId in messageIds)
        {
            var messageContext = await medchatClient.GetMessageContextAsync(chatContextUpdated.OrgId, chatContextUpdated.ChatId, messageId);
            logger.LogInformation("Received new message context: {Context}", JsonSerializer.Serialize(messageContext));
        }

        // Send another random message.
        await SendRandomMessageAsync(chatContextUpdated.OrgId, chatContextUpdated.ChatId);
    }

    private async Task SendRandomMessageAsync(Guid orgId, Guid chatId)
    {
        logger.LogInformation("Sending a random message.");
        var executionId = _chatIdToExecutionIdMap.GetValueOrDefault(chatId);
        if (executionId == Guid.Empty)
        {
            logger.LogWarning("No execution ID found for chat ID {ChatId}. Cannot return control to Medchat.", chatId);
            return;
        }

        var body = RandomMessageGenerator.GenerateRandomMessageBlocks();
        var success = await medchatClient.TrySendMessageAsync(orgId, chatId, body);

        if (!success)
            await medchatClient.ResumeChatBotExecutionAsync(orgId, _chatIdToExecutionIdMap[chatId], "Failure");
        else if (body.All(x => x is not InputMessageBlock))
            await medchatClient.ResumeChatBotExecutionAsync(orgId, _chatIdToExecutionIdMap[chatId], "Success");
    }
}