namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Block that presents a date picker input to the user.
/// </summary>
public class DatePickerInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(DatePickerInputMessageBlock);

    /// <summary>
    /// Optional placeholder text for the date picker input.
    /// </summary>
    public string? Placeholder { get; set; }

    /// <summary>
    /// Gets or sets the type of picker to be used, determining the selection behavior.
    /// </summary>
    public PickerType PickerType { get; set; } = PickerType.Single;

    /// <summary>
    /// Optional formatting configuration for displaying the date.
    /// </summary>
    public DateFormatOption? DateFormatOption { get; set; }

    /// <summary>
    /// Optional limit for how many days in the past the user can select a date.
    /// </summary>
    public int? DaysInThePastLimit { get; set; }

    /// <summary>
    /// Optional limit for how many days in the future the user can select a date.
    /// </summary>
    public int? DaysInTheFutureLimit { get; set; }
}
