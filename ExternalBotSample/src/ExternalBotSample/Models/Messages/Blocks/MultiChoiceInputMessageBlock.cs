namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Provides a set of options from which the user can select one or more choices.
/// </summary>
public class MultiChoiceInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(MultiChoiceInputMessageBlock);

    /// <summary>
    /// Gets or sets a value indicating whether multiple items can be selected at the same time.
    /// </summary>
    public bool IsMultiSelectEnabled { get; set; }
    
    /// <summary>
    /// Gets or sets the display mode for the multi-choice input.
    /// </summary>
    public MultiChoiceInputDisplayMode DisplayMode { get; set; }

    /// <summary>
    /// Optional label for the null option (e.g., "None").
    /// </summary>
    public string? NullOptionLabel { get; set; }

    /// <summary>
    /// Gets or sets the collection of options available for selection. At least one option must be provided.
    /// </summary>
    public List<MultiChoiceOption> Options { get; set; } = [];
}
