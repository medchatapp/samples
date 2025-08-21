namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Block that presents a time picker input to the user.
/// </summary>
public class TimePickerInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(TimePickerInputMessageBlock);

    /// <summary>
    /// Optional placeholder text for the time picker input.
    /// </summary>
    public string? Placeholder { get; set; }

    /// <summary>
    /// Gets or sets the type of picker to be used, determining the selection behavior.
    /// </summary>
    public PickerType PickerType { get; set; } = PickerType.Single;

    /// <summary>
    /// Optional configuration for steps in the time picker.
    /// </summary>
    public int? TimeIntervalInMinutes { get; set; }

    /// <summary>
    /// Optional limit for the start time of the picker. Must parse as a valid TimeOnly value.
    /// </summary>
    public string? StartTimeLimit { get; set; }

    /// <summary>
    /// Optional limit for the end time of the picker. Must parse as a valid TimeOnly value.
    /// </summary>
    public string? EndTimeLimit { get; set; }
}
