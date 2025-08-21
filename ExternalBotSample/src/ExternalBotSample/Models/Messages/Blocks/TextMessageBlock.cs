namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Represents a message block that contains readonly text content.
/// </summary>
public class TextMessageBlock : MessageBlock
{
    public override string Type => nameof(TextMessageBlock);

    /// <summary>
    /// Gets or sets the text content associated with this block.
    /// </summary>
    public required string Text { get; set; }
}