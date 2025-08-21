namespace ExternalBotSample;

public class MedchatConfiguration
{
    /// <summary>
    /// The base URL for the Medchat API. E.g. https://medchatapp.com/
    /// </summary>
    public required string BaseMedchatUrl { get; init; }

    /// <summary>
    /// The webhook secret used to validate incoming webhook requests from Medchat. In the Medchat application, this can be found
    /// under Admin (key) -> Developer -> Webhooks -> Choose your webhook -> Secret.
    /// </summary>
    public required string WebhookSecret { get; init; }

    /// <summary>
    /// This is a scoped access token that is used to authenticate API requests to Medchat. In the Medchat application, this can be found
    /// under Admin (key) -> Developer -> Medchat Auth -> Scoped Access Tokens -> Generate new token. See README for required permissions.
    /// </summary>
    public required string ApiAccessToken { get; init; }
}