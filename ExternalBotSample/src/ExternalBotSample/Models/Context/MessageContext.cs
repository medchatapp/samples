using System.Text.Json.Serialization;

namespace ExternalBotSample.Models.Context;

public class MessageContext
{
    /// <summary>
    /// Flattened user inputs from the chatbot or form.
    /// </summary>
    [JsonPropertyName("userInputs")]
    public ICollection<UserInput> UserInputs { get; set; } = [];

    /// <summary>
    /// Extracted metadata from the chat message.
    /// </summary>
    [JsonPropertyName("chatMetadata")]
    public List<ChatMetadata> ChatMetadata { get; set; } = [];
}