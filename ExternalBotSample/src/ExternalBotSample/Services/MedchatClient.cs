using ExternalBotSample.Models.Context;
using ExternalBotSample.Models.Messages.Blocks;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ExternalBotSample.Services;

public class MedchatClient(IHttpClientFactory httpClientFactory, ILogger<MedchatEventHandler> logger)
{
    public async Task<MessageContext> GetMessageContextAsync(Guid orgId, Guid chatId, Guid messageId)
    {
        var httpClient = httpClientFactory.CreateClient("MedchatApi");

        var response = await httpClient.GetAsync($"livechatapi/orgs/{orgId}/chats/{chatId}/messages/{messageId}/context");
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("Failed to retrieve message context: {StatusCode}", response.StatusCode);
            throw new InvalidOperationException("Failed to retrieve message context.");
        }

        var messageContext = JsonSerializer.Deserialize<MessageContext>(await response.Content.ReadAsStringAsync());

        if (messageContext != null)
            return messageContext;
        
        logger.LogError("Failed to deserialize message context: {StatusCode}", response.StatusCode);
        throw new InvalidOperationException("Failed to deserialize message context.");
    }

    public async Task<bool> TrySendMessageAsync(Guid orgId, Guid chatId, List<MessageBlock> messageBody)
    {
        var httpClient = httpClientFactory.CreateClient("MedchatApi");

        var payload = new
        {
            Body = messageBody
        };

        var jsonPayload = System.Text.Json.JsonSerializer.Serialize(payload);
        var content = new StringContent(jsonPayload, Encoding.UTF8);
        content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/vnd.medchat+json;v=1.0");
        var response = await httpClient.PostAsync($"livechatapi/orgs/{orgId}/chats/{chatId}/messages", content);
        logger.LogInformation("Posted message to Medchat with response: {StatusCode}", response.StatusCode);

        return response.IsSuccessStatusCode;
    }

    public async Task ResumeChatBotExecutionAsync(Guid orgId, Guid executionId, string returnValue)
    {
        var httpClient = httpClientFactory.CreateClient("MedchatApi");

        var payload = new
        {
            ReturnValue = returnValue
        };

        var jsonPayload = System.Text.Json.JsonSerializer.Serialize(payload);
        var content = new StringContent(jsonPayload, Encoding.UTF8);
        content.Headers.ContentType = MediaTypeHeaderValue.Parse("application/vnd.medchat+json;v=1.0");
        var response = await httpClient.PostAsync($"chatbotapi/orgs/{orgId}/execution/{executionId}/resume", content);
        logger.LogInformation("Returned control to Medchat with response: {StatusCode}", response.StatusCode);
    }
}