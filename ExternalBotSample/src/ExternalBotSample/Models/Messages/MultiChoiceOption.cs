namespace ExternalBotSample.Models.Messages;

public class MultiChoiceOption
{
    /// <summary>
    /// The optional text to be displayed in the dropdown. If not provided, the Value will be used as the display text.
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    /// Optional description text for the option, providing additional context or information.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The value associated with this option, which will be submitted when selected. It must be unique within the multi-choice options.
    /// </summary>
    public required string Value { get; set; }
}
