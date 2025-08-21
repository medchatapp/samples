using System.Text.Json.Serialization;

namespace ExternalBotSample.Models.Context;

public class ChatMetadata
{
    /// <summary>
    /// The ID of the message this metadata is associated with.
    /// </summary>
    [JsonPropertyName("messageId")]
    public Guid MessageId { get; set; }

    /// <summary>
    /// The block ID for the metadata.
    /// </summary>
    [JsonPropertyName("blockId")]
    public required string BlockId { get; set; }

    /// <summary>
    /// The value(s) associated with this metadata block.
    /// </summary>
    [JsonPropertyName("values")]
    public List<string> Values { get; set; } = [];
}