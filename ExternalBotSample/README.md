# Medchat External Bot Framework Demo

A minimalist demonstration of how to integrate with the Medchat external bot framework using ASP.NET Core. This sample shows how to receive webhook events, process them, and send messages back to Medchat.

## Purpose

This demo illustrates the essential patterns for building external bot integrations with Medchat:

- **Webhook verification** - Proving your endpoint can receive Medchat webhooks
- **Event processing** - Handling different types of webhook events
- **Message sending** - Posting messages and input blocks to chat conversations
- **Flow control** - Returning control to Medchat when your bot logic completes

## Instructions

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code
- Medchat organization with an established widget

### Medchat Organization Setup

#### Initial Webhook Configuration

> Reference the [Webhook Management](https://docs.medchatapp.com/docs/webhook-management) page for additional information about webhooks.

1. Log into your Medchat organization as a developer.
2. Navigate to Admin (key) -> Developer -> Webhooks.
3. Create a new webhook by clicking New Webhook.
   * Leave "Webhook status" disabled for now
   * Give your webhook a name (e.g. External Bot Demo)
   * Use any Payload URL (e.g. https://example.com/). We will update this later.
4. Make note of the new webhook's Secret, which will be used as our `WebhookSecret` setting later.
5. Under Webhook Events, add External Bots and Chat Context events.
   * External Bots - No filters
   * Chat Context - Recommended filter for a specific widget

#### Scoped Access Tokens

1. Log into your Medchat organization as a developer.
2. Navigate to Admin (key) -> Developer -> Medchat Auth.
3. Create a new token by clicking Generate new token.
   * Provide a descriptive name (e.g. External Bot Demo)
   * Set an appropriate expiration date
   * Select all Live Chat scopes as well as `impersonate.bot`.
   * Click Create token.
4. Make note of the created token, which will be used as our `ApiAccessToken` setting later; you will not be able to see this value again.

### ExternalBotSample Configuration Setup

Update your ExternalBotSample configuration with your Medchat credentials:

#### Update appsettings.Development.json
```json
{
  "Medchat": {
    "BaseMedchatUrl": "https://medchatapp.com/",
    "WebhookSecret": "your-webhook-secret-here",
    "ApiAccessToken": "your-api-access-token-here"
  }
}
```

> ⚠️ **Security Note**: Never commit real secrets to version control.

### Run the Application

```bash
cd ExternalBotSample
dotnet run
```

The application will start on `https://localhost:5216`.

### Configure [Ngrok](https://ngrok.com/)

Your local development service will not be reachable by Medchat servers at this point. Run Ngrok (or an equivalent tool) to expose the ExternalBotSample service to the internet.

```bash
.\ngrok.exe http 5000
```

Ngrok will issue a public domain that will route requests to your local development service. E.g. `https://896499453d2a.ngrok-free.app -> http://localhost:5000`.

### Update Webhook in Medchat

1. Return to Admin (key) -> Developer -> Webhooks -> Select your webhook.
2. Set your webhook's Payload URL to `{ngrokUrl}/webhook` (e.g. `https://896499453d2a.ngrok-free.app/webhook`)
3. The system should automatically verify your webhook using the GET `/webhook?challengeCode=xxx` endpoint.
4. Toggle your Webhook Status to enabled in order to start receiving events.

> ⚠️ If your webhook's status does not change to Verified, confirm that your ExternalBotSample service is running, Ngrok is appropriately configured, and you have the correct Payload URL configured on your webhook.

## ExternalBotSample API Endpoints

### Webhook Verification
```
GET /webhook?challengeCode={code}
```

Medchat calls this endpoint to verify your webhook can receive events. The endpoint computes an HMAC signature of the challenge code using your webhook secret.

**Response:**
```json
{
  "challengeCode": "abc123",
  "challengeResponse": "computed-hmac-signature"
}
```

### Webhook Event Processing
```
POST /webhook
```

Receives webhook events from Medchat. Events are validated, queued for background processing, and a 200 response is returned immediately.

**Headers:**
- `Date`: RFC 2822 formatted timestamp
- `x-medchat-signature-sha256`: HMAC signature for request validation

## 📨 Webhook Events

The demo handles these webhook event types:

### ExternalBotFlowTriggered
Sent when a user reaches an external bot flow step in a Medchat conversation.

```json
{
  "Type": "ExternalBotFlowTriggered",
  "Timestamp": "2020-09-11T18:20:48.2678017Z",
  "OrgId": "<guid>",
  "ChatId": "<guid>",
  "ChatBotId": "<guid>",
  "ExecutionId": "<guid>",
  "ChatBotName": "Appointment Scheduling Bot",
  "ExternalBotFlowStepIdentifier": "some-identifier"
}
```

### ChatContextUpdated
Sent when the chat context changes (e.g., user submits a form, provides input).

```json
{
  "Type": "ChatContextUpdated",
  "EventId": "<guid>",
  "ChatId": "<guid>",
  "OrgId": "<guid>",
  "Timestamp": "2022-06-09T14:20:44.8049692Z",
  "Updates": [
    {
      "Type": "UserInputAdded",
      "BlockId": "<string>",
      "MessageId": "<guid>",
      "RequestMessageId": "<guid>"
    }
  ]
}
```

## 💬 Sending Messages

The demo shows how to send various types of message blocks. It has a RandomMessageGenerator class to cycle through a wide variety of message block types.

## 🔄 Flow Control

When your bot completes its logic, return control to Medchat using the POST `chatbotapi/orgs/{orgId}/execution/{executionId}/resume` endpoint.

**Return Values:**

You may provide arbitrary string return values to the `resume` endpoint. The return value may be used to control branching inside of the Medchat chatbot. This sample application returns one of the following values:

- `"Success"` - Bot logic completed successfully
- `"Failure"` - Bot encountered an error

## 🏭 Production Considerations

This is a **demo application**. It is meant to illustrate specific concepts, NOT to be used in a production environment without appropriate modifications.

## 📚 Additional Resources

- [Medchat API Documentation](https://docs.medchatapp.com/)
- [External Bot Flow Guide](https://docs.medchatapp.com/docs/external-bots)
- [Webhooks](https://docs.medchatapp.com/docs/webhooks)

## 🐛 Troubleshooting

### Common Issues

**Webhook verification fails**
- Check that your webhook secret matches the one configured in Medchat
- Verify the signature computation logic
- Ensure your endpoint is accessible from the internet

**Messages not appearing in chat**
- Verify your API access token has the correct permissions
- Check that the chat ID and org ID are correct
- Ensure you're using the correct content type header
- Validate the response of this code: `var response = await httpClient.PostAsync($"livechatapi/orgs/{orgId}/chats/{chatId}/messages", content);`

**Events not being processed**
- Check application logs for errors
- Verify webhook signature validation is passing

## 📄 License

This sample is provided as-is for demonstration purposes. Modify as needed for your use case.
