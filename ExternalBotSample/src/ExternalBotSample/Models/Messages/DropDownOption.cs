namespace ExternalBotSample.Models.Messages;

/// <summary>
/// Represents an option in a dropdown list, consisting of display text and a corresponding value.
/// </summary>
public class DropDownOption
{
    /// <summary>
    /// The optional text to be displayed in the dropdown. If not provided, the Value will be used as the display text.
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// The value associated with this option, which will be submitted when selected. It must be unique within the dropdown options.
    /// </summary>
    public required string Value { get; set; }
}
