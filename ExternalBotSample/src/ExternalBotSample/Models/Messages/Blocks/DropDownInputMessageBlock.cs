namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Provides a dropdown menu for users to select from a list of options. Optionally, it can allow users to input custom values.
/// </summary>
public class DropDownInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(DropDownInputMessageBlock);

    /// <summary>
    /// An optional placeholder text displayed when no option is selected.
    /// </summary>
    public string? Placeholder { get; set; }

    /// <summary>
    /// Controls whether the user can enter a custom value that is not present in the list of options.
    /// </summary>
    public bool AllowCustomInput { get; set; }

    /// <summary>
    /// Gets or sets the collection of options available for a dropdown menu. If AllowCustomInput is false,
    /// this list must contain at least one option.
    /// </summary>
    public List<DropDownOption> Options { get; set; } = [];
}
