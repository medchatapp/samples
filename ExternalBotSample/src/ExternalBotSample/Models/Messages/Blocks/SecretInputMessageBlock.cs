namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Represents an input message block that contains sensitive or secret information.
/// </summary>
public class SecretInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(SecretInputMessageBlock);

    /// <summary>
    /// Optional placeholder text for the secret input field.
    /// </summary>
    public string? Placeholder { get; set; }
}
