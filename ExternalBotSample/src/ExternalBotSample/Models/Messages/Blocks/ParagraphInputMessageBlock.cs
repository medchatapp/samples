namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Represents an input message block that allows for multi-line text input.
/// </summary>
public class ParagraphInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(ParagraphInputMessageBlock);

    /// <summary>
    /// Optional placeholder text to display when the input is empty.
    /// </summary>
    public string? Placeholder { get; set; }
}
