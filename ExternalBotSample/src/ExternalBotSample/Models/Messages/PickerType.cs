using System.Text.Json.Serialization;

namespace ExternalBotSample.Models.Messages;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PickerType
{
    Single,
    Range
}
