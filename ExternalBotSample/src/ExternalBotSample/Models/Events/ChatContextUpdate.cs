using System.Text.Json.Serialization;

namespace ExternalBotSample.Models.Events;

[JsonConverter(typeof(ChatContextUpdateConverter))]
public abstract class ChatContextUpdate
{
    public abstract string Type { get; }
}