namespace ExternalBotSample.Models.Messages.Blocks;

/// <summary>
/// Block that presents a numeric scale input to the user, allowing them to select a value within a specified range.
/// </summary>
public class ScaleInputMessageBlock : InputMessageBlock
{
    public override string Type => nameof(ScaleInputMessageBlock);

    /// <summary>
    /// Minimum value of the scale. Must be less than or equal to MaxValue.
    /// </summary>
    public int MinValue { get; set; } = 1;

    /// <summary>
    /// Maximum value of the scale. Must be greater than or equal to MinValue.
    /// </summary>
    public int MaxValue { get; set; } = 10;

    /// <summary>
    /// Optional label for the minimum value of the scale.
    /// </summary>
    public string? MinLabel { get; set; }

    /// <summary>
    /// Optional label for the maximum value of the scale.
    /// </summary>
    public string? MaxLabel { get; set; }

    /// <summary>
    /// Size of each step in the scale. Must be a positive integer.
    /// </summary>
    public int Step { get; set; } = 1;
}
