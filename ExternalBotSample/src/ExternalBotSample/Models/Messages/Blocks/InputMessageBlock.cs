namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Base class for message blocks that represent input fields.
/// </summary>
public abstract class InputMessageBlock : MessageBlock
{
    /// <summary>
    /// Optional label for the input field.
    /// </summary>
    public string? Label { get; set; }
    
    /// <summary>
    /// Optional default values for the input field.
    /// </summary>
    public List<string>? DefaultValues { get; set; }

    /// <summary>
    /// The name of an attribute to set with the input value when the form is submitted.
    /// </summary>
    public string? AttributeReferenceToSet { get; set; }
}
