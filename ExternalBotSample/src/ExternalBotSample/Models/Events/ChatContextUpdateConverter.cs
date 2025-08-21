using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExternalBotSample.Models.Events;

/// <summary>
/// Custom JSON converter for ChatContextUpdate that handles duplicate type properties.
/// This converter is more forgiving and will look for either "type" or "Type" properties.
/// </summary>
public class ChatContextUpdateConverter : JsonConverter<ChatContextUpdate>
{
    public override ChatContextUpdate? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Read the JSON as a JsonDocument to examine properties
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        // Try to find the type discriminator - check both "type" and "Type"
        string? typeValue = null;
        
        if (root.TryGetProperty("Type", out var typeProp))
        {
            typeValue = typeProp.GetString();
        }
        else if (root.TryGetProperty("type", out var lowerTypeProp))
        {
            typeValue = lowerTypeProp.GetString();
        }

        if (string.IsNullOrEmpty(typeValue))
        {
            throw new JsonException("No type discriminator found in ChatContextUpdate JSON");
        }

        // Get the raw JSON text to deserialize to concrete type
        var rawJson = root.GetRawText();

        // Create options without this converter to avoid infinite recursion
        var optionsWithoutConverter = new JsonSerializerOptions(options);
        optionsWithoutConverter.Converters.Remove(optionsWithoutConverter.Converters.FirstOrDefault(c => c is ChatContextUpdateConverter));

        // Determine the concrete type based on the discriminator value
        return typeValue switch
        {
            nameof(ChatMetadataAdded) => JsonSerializer.Deserialize<ChatMetadataAdded>(rawJson, optionsWithoutConverter),
            nameof(UserInputAdded) => JsonSerializer.Deserialize<UserInputAdded>(rawJson, optionsWithoutConverter),
            _ => throw new JsonException($"Unknown ChatContextUpdate type: {typeValue}")
        };
    }

    public override void Write(Utf8JsonWriter writer, ChatContextUpdate value, JsonSerializerOptions options)
    {
        // Use the default serialization for writing
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}
