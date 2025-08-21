using System.Text.Json.Serialization;

namespace ExternalBotSample.Models.Context;

/// <summary>
/// Represents values received from a user in response to a chatbot or form input.
/// </summary>
public class UserInput
{
    /// <summary>
    /// The ID of the submitted message this structured input was derived from. 
    /// </summary>
    [JsonPropertyName("messageId")]
    public Guid MessageId { get; set; }

    /// <summary>
    /// The ID of the message this structured input was responding to.
    /// </summary>
    [JsonPropertyName("requestMessageId")]
    public Guid RequestMessageId { get; set; }

    /// <summary>
    /// The block ID of the input.
    /// </summary>
    [JsonPropertyName("blockId")]
    public required string BlockId { get; set; }

    /// <summary>
    /// The text prompt from the block.
    /// </summary>
    [JsonPropertyName("label")]
    public string? Label { get; set; }

    /// <summary>
    /// The value(s) the user provided when prompted for input
    /// </summary>
    [JsonPropertyName("values")]
    public List<string> Values { get; set; } = [];
}