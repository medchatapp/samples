namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Represents a message block that contains a text input field with an associated label.
/// </summary>
public class TextInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(TextInputMessageBlock);

    /// <summary>
    /// Optional placeholder for the text input field.
    /// </summary>
    public string? Placeholder { get; set; }
}