namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Non-rendered block for storing metadata. Note: This block is not displayed to users, but it is included in message payloads,
/// so it should NOT be used for sensitive information.
/// </summary>
public class MetadataMessageBlock : MessageBlock
{
    public override string Type => nameof(MetadataMessageBlock);

    /// <summary>
    /// The collection of values associated with this metadata block.
    /// </summary>
    public List<string> Values { get; set; } = [];
}
